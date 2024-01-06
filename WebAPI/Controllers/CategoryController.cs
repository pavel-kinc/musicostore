using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Helpers;
using BusinessLayer.DTOs;
using static WebAPI.Helpers.DTOMapper;
using BusinessLayer.Services;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetCategoryList(bool? convertToXml = false)
        {
            var categories = await _categoryService.GetCategoriesAsync(null);

            return Ok(categories);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetCategory(int id, bool? convertToXml = false)
        {
            var category = await _categoryService.GetCategoryAsync(id);

            if (category == null)
            {
                return NotFound("No Category was found.");
            }

            return Ok(category);
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateCategory(CategoryRequestDTO model, bool? convertToXml = false)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var category = await _categoryService.CreateCategoryAsync(model);

            return Ok(category);
        }

        [HttpPut]
        [Route("{id}/update")]
        public async Task<IActionResult> UpdateCategory(int id, CategoryRequestDTO model, bool? convertToXml = false)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var category = await _categoryService.UpdateCategoryAsync(id,model);

            if (category == null)
            {
                return NotFound("No Category was found.");
            }

            return Ok(category);
        }

        [HttpDelete]
        [Route("{id}/delete")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            switch (await _categoryService.DeleteCategoryByIdAsync(id))
            {
                case BusinessLayer.Helpers.ResponseEnum.Ok:
                    return Ok();
                case BusinessLayer.Helpers.ResponseEnum.BadRequest:
                    return BadRequest("Category cannot be deleted, reference in product exists.");
                case BusinessLayer.Helpers.ResponseEnum.NotFound:
                    return NotFound("No Category was found.");
                default:
                    return StatusCode(500);
            }
        }
    }
}
