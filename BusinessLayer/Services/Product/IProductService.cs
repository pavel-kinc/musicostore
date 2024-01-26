using BusinessLayer.DTOs;
using BusinessLayer.Helpers;

namespace BusinessLayer.Services
{
    public interface IProductService : IBaseService
    {
        public Task<(IList<ProductSummaryDTO>, int totalCount)> GetProductsAsync(int page = 1,
            int pageSize = 10, int[]? productIds = null, bool hideUnpublished = false);

        public Task<ProductDetailDTO?> GetProductAsync(int productId, bool hideUnpublished = false);

        public Task<(List<ProductSummaryDTO>, int totalCount)> GetProductsParamsAsync(
            string? name = null, string? description = null, 
            double? lowerPrice = null, double? upperPrice = null, 
            List<string>? category = null, List<string>? manufacturer = null, bool hideUnpublished = false,
            int page = 1, int pageSize = 10, int[]? productIds = null);

        public Task<List<ProductSummaryDTO>> GetProductsByIdsParamsAsync(
            int? categoryId, int? manufacturerId, bool hideUnpublished = false);

        public Task<List<ProductDetailDTO>> GetProductsByNameAsync(string productName, int resultLimit);

        public Task<(ProductDetailDTO?, ResponseEnum)> CreateProductAsync(ProductDTO productDTO);

        public Task<(ProductDetailDTO?, ResponseEnum)> UpdateProductAsync(int id, ProductDTO productDTO);

        public Task<ResponseEnum> UpdateProductStockAsync(int productId, int lowerStockBy);

        public Task<ResponseEnum> PublishProductAsync(int id, bool publish);

        public Task<ResponseEnum> DeleteProductByIdAsync(int productId);
    }
}
