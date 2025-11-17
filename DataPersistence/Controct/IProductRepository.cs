using ControllerBasedAPI.Models;

namespace DataPersistence.Controct
{
    public interface IProductRepository
    {
        Task<bool> AddProductAsync(Product product);
        Task<bool> AddProductReviewAsync(ProductReview productReview);
        Task<bool> DeleteProductAsync(int id);
        Task<bool> ExistsByIdAsync(int id);
        Task<bool> ExistsByNameAsync(string? name);
        Task<Product?> GetProductByIdAsync(int productId);
        Task<List<ProductReview>> GetProductReviewsAsync(int productId);
        Task<List<Product>> GetProductsPageAsync(int Page = 1, int PageSize = 10);
        Task<ProductReview?> GetReviewAsync(int productId, int reviewId);
        Task<int> ProductCountAsync();
        Task<bool> UpdateProductAsync(Product updateProduct);
    }
}