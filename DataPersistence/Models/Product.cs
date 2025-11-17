namespace ControllerBasedAPI.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public decimal AvarageRating { get; set; }

        public ICollection<ProductReview> ProductReviews { get; set; }=new HashSet<ProductReview>();
    }
}
