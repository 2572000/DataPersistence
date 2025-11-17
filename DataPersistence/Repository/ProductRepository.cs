using ControllerBasedAPI.Models;
using DataPersistence.Controct;
using DataPersistence.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DataPersistence.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _dbContext;

        public ProductRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task<int> ProductCountAsync() => await _dbContext.Products.CountAsync();

        public async Task<List<Product>> GetProductsPageAsync(int Page = 1, int PageSize = 10)
        {
            var products = await _dbContext.Products.Skip((Page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            return products;
        }

        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == productId);
            if (product == null)
                return null;
            return product;
        }

        public async Task<List<ProductReview>> GetProductReviewsAsync(int productId)
        {
            var reviews = await _dbContext.ProductReviews.Where(r => r.ProductId == productId).ToListAsync();
            return reviews;
        }


        public async Task<ProductReview?> GetReviewAsync(int productId, int reviewId)
        {
            var review = await _dbContext.ProductReviews.FirstOrDefaultAsync(r => r.Id == reviewId && r.ProductId == productId);
            if (review == null)
                return null;
            return review;
        }

        public async Task<bool> AddProductAsync(Product product)
        {
            await _dbContext.Products.AddAsync(product);
            return true;
        }


        public async Task<bool> AddProductReviewAsync(ProductReview productReview)
        {
            if (_dbContext.Products.Any(p => p.Id == productReview.ProductId))
                return false;
            await _dbContext.ProductReviews.AddAsync(productReview);
            await _dbContext.SaveChangesAsync();
            return true;
        }


        public async Task<bool> UpdateProductAsync(Product updateProduct)
        {
            var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == updateProduct.Id);
            if (product == null)
                return false;
            product.Name = updateProduct.Name;
            product.Price = updateProduct.Price;
            return true;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (product is null)
                return false;

            _dbContext.Products.Remove(product);
            //_dbContext.ProductReviews.RemoveRange(r => r.ProductId == id);
            return true;
        }

        public async Task<bool> ExistsByIdAsync(int id) => await _dbContext.Products.AnyAsync(p => p.Id == id);
        public async Task<bool> ExistsByNameAsync(string? name) => await _dbContext.Products.AnyAsync(p => p.Name == name);
    }
}
