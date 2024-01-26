using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Xml.Linq;
using WebAPI.Helpers;
using BusinessLayer.DTOs;
using BusinessLayer.Services;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> GetProductList(int page = 1,
            int pageSize = 10, bool? convertToXml = false)
        {
            var (products, ignored) = await _productService.GetProductsAsync(page, pageSize, null);

            if (products == null)
            {
                return NotFound("No Products were found.");
            }

            return Ok(products);
        }

        [HttpGet]
        [Route("fetchByParams")]
        public async Task<IActionResult> GetProductListByParams(string? name, string? description,
            double? lowerPrice, double? upperPrice,
            [FromQuery] string[]? category, [FromQuery] string[]? manufacturer,
            bool? convertToXml = false)
        {

            var categories = category?.ToList();
            var manufacturers = manufacturer?.ToList();
            var (products,_) = await _productService.GetProductsParamsAsync(
                name, description, lowerPrice, upperPrice, categories, manufacturers);

            if (products == null)
            {
                return NotFound("No Products were found.");
            }

            return Ok(products);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetProduct(int id, bool? convertToXml = false)
        {
            var product = await _productService.GetProductAsync(id);

            if (product == null)
            {
                return NotFound("No Product was found.");
            }

            return Ok(product);
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateProduct(ProductDTO model, bool? convertToXml = false)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            (var product, var response) = await _productService.CreateProductAsync(model);

            return response switch
            {
                BusinessLayer.Helpers.ResponseEnum.Ok => Ok(product),
                BusinessLayer.Helpers.ResponseEnum.BadRequest => BadRequest(
                    "Product cannot be deleted, reference in orders exists."),
                BusinessLayer.Helpers.ResponseEnum.NotFound => NotFound("No Product was found."),
                BusinessLayer.Helpers.ResponseEnum.Invalid => ValidationProblem("Manufacturer or Categories Invalid"),
                _ => StatusCode(500),
            };
        }


        [HttpPut]
        [Route("{id}/update")]
        public async Task<IActionResult> UpdateProduct(int id, ProductDTO model, bool? convertToXml = false)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            (var product, var response) = await _productService.UpdateProductAsync(id, model);

            return response switch
            {
                BusinessLayer.Helpers.ResponseEnum.Ok => Ok(product),
                BusinessLayer.Helpers.ResponseEnum.BadRequest => BadRequest(
                    "Product cannot be deleted, reference in orders exists."),
                BusinessLayer.Helpers.ResponseEnum.NotFound => NotFound("No Product was found."),
                BusinessLayer.Helpers.ResponseEnum.Invalid => ValidationProblem("Manufacturer or Categories Invalid"),
                _ => StatusCode(500),
            };
        }

        [HttpDelete]
        [Route("{id}/delete")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _productService.DeleteProductByIdAsync(id);

            return response switch
            {
                BusinessLayer.Helpers.ResponseEnum.Ok => Ok(),
                BusinessLayer.Helpers.ResponseEnum.BadRequest => BadRequest(
                    "Product cannot be deleted, reference in orders exists."),
                BusinessLayer.Helpers.ResponseEnum.NotFound => NotFound("No Product was found."),
                BusinessLayer.Helpers.ResponseEnum.Invalid => ValidationProblem("Manufacturer or Categories Invalid"),
                _ => StatusCode(500),
            };
        }
    }
}