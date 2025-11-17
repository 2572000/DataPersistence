using ControllerBasedAPI.Models;

namespace ControllerBasedAPI.Response
{
    public class ProductReviewResponse
    {
        public int ReviewId { get; set; }
        public int ProductId { get; set; }
        public string? Review { get; set; }
        public int stars { get; set; }



        private ProductReviewResponse()
        {
            
        }

        public static ProductReviewResponse FromModel(ProductReview? review)
        {
            if(review ==null)
                throw new ArgumentNullException(nameof(review), "Cant Create a Response From A Null review");
            return new ProductReviewResponse
            {
                ReviewId = review.Id,
                ProductId = review.ProductId,
                Review = review.Reviewer,
                stars = review.Stars
            };
        }

        public static IEnumerable<ProductReviewResponse> FromModel(IEnumerable<ProductReview> reviews)
        {
            if (reviews == null)
                throw new ArgumentNullException(nameof(reviews), "Cant Create a Response From A Null review");
                
            return reviews.Select(FromModel);
        }

    }
}