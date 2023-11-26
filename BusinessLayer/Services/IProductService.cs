using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services
{
    public interface IProductService : IBaseService
    {
        public Task<List<ProductDetailDTO>> GetProductsAsync(int[]? productIds = null);

        public Task<ProductDetailDTO?> GetProductAsync(int productId);

        public Task<List<ProductDetailDTO>> GetProductsParamsAsync(
            string? name, string? description, 
            double? lowerPrice, double? upperPrice, 
            string? category, string? manufacturer);

        public Task<(ProductDetailDTO?, ResponseEnum)> CreateProductAsync(ProductDTO productDTO);

        public Task<(ProductDetailDTO?, ResponseEnum)> UpdateProductAsync(int id, ProductDTO productDTO);

        public Task<ResponseEnum> DeleteProductByIdAsync(int productId);
    }
}
