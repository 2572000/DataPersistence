using ControllerBasedAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataPersistence.Data.Configurations
{
    public class ProductReviewConfigurations:IEntityTypeConfiguration<ProductReview>
    {
        public void Configure(EntityTypeBuilder<ProductReview> builder)
        {
            builder.Property(r=>r.Reviewer)
                .IsRequired()
                .HasMaxLength(100);
           
            builder.Property(r=>r.Stars)
                .IsRequired();

            builder.HasData([

            new ProductReview { Id = 1, ProductId = 1, Reviewer = "Ali", Stars = 3 },
            new ProductReview { Id = 2, ProductId = 1, Reviewer = "Sara", Stars = 5 },
            new ProductReview { Id = 3, ProductId = 2, Reviewer = "Omar", Stars = 4 },
            new ProductReview { Id = 4, ProductId = 3, Reviewer = "Lina", Stars = 2 },
            new ProductReview { Id = 5, ProductId = 3, Reviewer = "Ahmed", Stars = 4 },
           
                ]);
        }
    
    }
}
