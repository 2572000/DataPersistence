using ControllerBasedAPI.Models;

namespace ControllerBasedAPI.Response
{
    public class ProductResponse
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public decimal AvarageRating { get; set; }

        public List<ProductReviewResponse>? Reviews { get; set; } = default;

        private ProductResponse()
        {
            
        }

        public static ProductResponse FromModel(Product? product,IEnumerable<ProductReview>? reviews=null)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product), "Cant Create a Response From A Null Product");
            var response= new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                AvarageRating= product.AvarageRating
            };
            if (reviews != null)
            {
                response.Reviews = ProductReviewResponse.FromModel(reviews).ToList();
            }
            return response;
        }

        public static IEnumerable<ProductResponse> FromModels(IEnumerable<Product> products)
        {
            if (products == null)
                throw new ArgumentNullException(nameof(products), "Cant Create a Response From A Null Product List");
            return products.Select(p=> FromModel(p));
        }

    }
}
