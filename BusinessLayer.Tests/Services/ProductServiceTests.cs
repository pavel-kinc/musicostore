using BusinessLayer.DTOs;
using BusinessLayer.Services;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestUtilities.MockedObjects;

namespace BusinessLayer.Tests.Services
{
    public class ProductServiceTests
    {
        private DbContextOptions<SeminarDbContext> _dbContextOptions;
        private SeminarDbContext _dbContext;
        private IProductService _productService;

        public ProductServiceTests()
        {
            _dbContextOptions = MockedDBContext.GenerateNewInMemoryDBContextOptons();
            _dbContext = MockedDBContext.CreateFromOptions(_dbContextOptions);
            _productService = new ProductService(_dbContext);
        }

        [Fact]
        public async Task GetProductAsync_ShouldReturnProductDTO()
        {
            int productId = 5;

            var result = await _productService.GetProductAsync(productId);

            Assert.NotNull(result);
            Assert.Equal(productId, result.Id);
        }

        [Fact]
        public async Task GetProductAsync_WithInvalidId_ShouldReturnNull()
        {
            int productId = 8;

            var result = await _productService.GetProductAsync(productId);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetProductAsync_IsNotPublished_ShouldNotReturnNull()
        {
            int productId = 6;

            var result = await _productService.GetProductAsync(productId);

            Assert.NotNull(result);
        }

        [Fact]
        public async Task GetProductsAsync_ShouldReturnList()
        {
            var (result, totalCount) = await _productService.GetProductsAsync();

            Assert.NotNull(result);
<<<<<<< HEAD
            Assert.Equal(7, result.Count);
=======
            // Only includes IsPublished products
            Assert.Equal(6, result.Count);
            Assert.Equal(totalCount, result.Count);
>>>>>>> ML-3-MVC-Models-Controllers
        }

        [Fact]
        public async Task GetProductsAsync_WithProductIds_ShouldReturnFilteredList()
        {
            int[] productIds = { 1, 3, 7 };
            var (result, totalCount) = await _productService.GetProductsAsync(1, productIds.Length, productIds);

            Assert.NotNull(result);
            Assert.All(result, product => Assert.Contains(product.Id, productIds));
            Assert.Equal(3, result.Count);
            Assert.Equal(totalCount, result.Count);
        }

        [Fact]
        public async Task GetProductsParamsAsync_ShouldReturnFilteredList()
        {
            var name = "Piano";
            var upperPrice = 1200.00;
            var manufacturer = "Roland";

            var result = await _productService.GetProductsParamsAsync(name, null, null, upperPrice, null, manufacturer);

            Assert.NotNull(result);
            Assert.Equal(4, result.First().Id);
            Assert.Single(result);
        }

        [Fact]
        public async Task CreateProductAsync_ShouldReturnOkAndProductDTO()
        {
            var productDTO = new ProductDTO
            {
                Name = "Fender American Ultra Jazz Bass",
                Price = 1899.99,
                Stock = 3,
                ManufacturerId = 1, // Fender
                IsPublished = true,
                Description =
                    "Fender American Ultra Jazz Bass: A top-of-the-line bass guitar offering versatile tones suitable for all music genres, with advanced features for supreme playability and comfort.",
                CategoryIds = new[] { 3 },
            };


            var (result, response) = await _productService.CreateProductAsync(productDTO);

            Assert.Equal(Helpers.ResponseEnum.Ok, response);
            Assert.NotNull(result);
            Assert.Equal("Fender American Ultra Jazz Bass", result.Name);
        }

        [Fact]
        public async Task UpdateProductAsync_ShouldReturnOkAndProductDTO()
        {
            var productId = 1;

            var productDTO = new ProductDTO
            {
                Name = "Fender Stratocaster Electric Guitar",
                Price = 800.0,
                Stock = 5,
                ManufacturerId = 1, // Fender
                IsPublished = true,
                Description =
                    "A classic electric guitar known for its rich tone and versatility in various music genres.",
                CategoryIds = new[] { 3 },
            };


            var (result, response) = await _productService.UpdateProductAsync(productId, productDTO);

            Assert.Equal(Helpers.ResponseEnum.Ok, response);
            Assert.NotNull(result);
            Assert.Equal(800.0, result.Price);
        }

        [Fact]
        public async Task DeleteProductByIdAsync_ShouldReturnOk()
        {
            // this product isn't in any orders  -> can be deleted
            var productId = 7;

            var product = await _dbContext.Products
                .AsNoTracking()
                .Where(x => x.Id == productId)
                .FirstOrDefaultAsync();

            Assert.NotNull(product);

            var response = await _productService.DeleteProductByIdAsync(productId);
            Assert.Equal(Helpers.ResponseEnum.Ok, response);

            var deletedProduct = await _dbContext.Products
                .AsNoTracking()
                .Where(x => x.Id == productId)
                .FirstOrDefaultAsync();

            Assert.Null(deletedProduct);
        }
    }
}