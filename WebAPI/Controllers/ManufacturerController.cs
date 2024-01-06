using BusinessLayer.Services;
using Microsoft.AspNetCore.Mvc;
using BusinessLayer.DTOs;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ManufacturerController : ControllerBase
    {
        private readonly IManufacturerService _manufacturerService;

        public ManufacturerController(IManufacturerService manufacturerService)
        {
            _manufacturerService = manufacturerService;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetManufacturerList(bool? convertToXml=false)
        {
            //if this is too slow, just select needed columns
            //or select only needed columns into new object
            var manufacturers = await _manufacturerService.GetManufacturersAsync(null);

            return Ok(manufacturers);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetManufacturer(int id, bool? convertToXml = false)
        {
            var manufacturer = await _manufacturerService.GetManufacturerAsync(id);

            if (manufacturer == null)
            {
                return NotFound("No Manufacturer was found.");
            }

            return Ok(manufacturer);
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateManufacturer(ManufacturerRequestDTO model, bool? convertToXml = false)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var manufacturer = await _manufacturerService.CreateManufacturerAsync(model);

            return Ok(manufacturer);
        }

        [HttpPut]
        [Route("{id}/update")]
        public async Task<IActionResult> UpdateManufacturer(int id, ManufacturerRequestDTO model, bool? convertToXml = false)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var manufacturer = await _manufacturerService.UpdateManufacturerAsync(id, model);

            if (manufacturer == null)
            {
                return NotFound("No Manufacturer was found.");
            }

            return Ok(manufacturer);
        }

        [HttpDelete]
        [Route("{id}/delete")]
        public async Task<IActionResult> DeleteManufacturer(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            switch (await _manufacturerService.DeleteManufacturerByIdAsync(id))
            {
                case BusinessLayer.Helpers.ResponseEnum.Ok:
                    return Ok();
                case BusinessLayer.Helpers.ResponseEnum.BadRequest:
                    return BadRequest("Manufacturer cannot be deleted, reference in product exists.");
                case BusinessLayer.Helpers.ResponseEnum.NotFound:
                    return NotFound("No Manufacturer was found.");
                default:
                    return StatusCode(500);
            }
        }

    }
}
