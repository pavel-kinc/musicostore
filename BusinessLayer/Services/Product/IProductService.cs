using BusinessLayer.DTOs;
using BusinessLayer.Helpers;

namespace BusinessLayer.Services
{
    public interface IProductService : IBaseService
    {
        public Task<(IList<ProductDetailDTO>, int totalCount)> GetProductsAsync(int page = 1,
            int pageSize = 10, int[]? productIds = null, bool hideUnpublished = false);

        public Task<ProductDetailDTO?> GetProductAsync(int productId, bool hideUnpublished = false);

        public Task<List<ProductDetailDTO>> GetProductsParamsAsync(
            string? name, string? description, 
            double? lowerPrice, double? upperPrice, 
            string? category, string? manufacturer, bool hideUnpublished = false);

        public Task<List<ProductDetailDTO>> GetProductsByIdsParamsAsync(
            int? categoryId, int? manufacturerId, bool hideUnpublished = false);

        public Task<(ProductDetailDTO?, ResponseEnum)> CreateProductAsync(ProductDTO productDTO);

        public Task<(ProductDetailDTO?, ResponseEnum)> UpdateProductAsync(int id, ProductDTO productDTO);

        public Task<ResponseEnum> PublishProductAsync(int id, bool publish);

        public Task<ResponseEnum> DeleteProductByIdAsync(int productId);
    }
}
