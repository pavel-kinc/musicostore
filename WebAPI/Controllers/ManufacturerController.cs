using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Helpers;
using WebAPI.Models;
using static WebAPI.Helpers.DTOMapper;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ManufacturerController : ControllerBase
    {
        private readonly SeminarDbContext _dbContext;

        public ManufacturerController(SeminarDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetManufacturerList()
        {
            //if this is too slow, just select needed columns
            //or select only needed columns into new object
            var manufacturer = await _dbContext.Manufacturers
                .Select(a => MapToManufacturer(a))
                .ToListAsync();

            if (manufacturer == null)
            {
                return NotFound("No Manufacturer was found.");
            }

            return Ok(manufacturer);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetManufacturer(int id)
        {
            var manufacturer = await GetManufacturerById(id);

            if (manufacturer == null)
            {
                return NotFound("No Manufacturer was found.");
            }

            return Ok(MapToManufacturer(manufacturer));
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateManufacturer(ManufacturerDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var manufacturer = new Manufacturer()
            {
                Name = model.Name,
            };

            _dbContext.Manufacturers
                .Add(manufacturer);

            await _dbContext.SaveChangesAsync();

            return Ok(MapToManufacturer(manufacturer));
        }

        [HttpPut]
        [Route("{id}/update")]
        public async Task<IActionResult> UpdateManufacturer(int id, ManufacturerDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var manufacturer = await GetManufacturerById(id);

            if (manufacturer == null)
            {
                return NotFound("No Manufacturer was found.");
            }

            _dbContext.Manufacturers
                .Update(manufacturer);

            await _dbContext.SaveChangesAsync();

            return Ok(MapToManufacturer(manufacturer));
        }

        [HttpDelete]
        [Route("{id}/delete")]
        public async Task<IActionResult> DeleteManufacturer(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var manufacturer = await GetManufacturerById(id);

            if (manufacturer == null)
            {
                return NotFound("No Manufacturer was found.");
            }

            if (_dbContext.Products.Any(p => p.ManufacturerId == manufacturer.Id))
            {

                return BadRequest("Manufacturer cannot be deleted, reference in product exists.");
            }

            _dbContext.Manufacturers
                .Remove(manufacturer);

            await _dbContext.SaveChangesAsync();

            return Ok();
        }

        private async Task<Manufacturer?> GetManufacturerById(int id)
        {
            return await _dbContext.Manufacturers
                .AsNoTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
        }
    }
}
