using ControllerBasedAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataPersistence.Data.Configurations
{
    public class ProductConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p=>p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p=>p.Price)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(p => p.AvarageRating)
              .IsRequired()
              .HasColumnType("decimal(18,2)");

            builder.HasMany(p=>p.ProductReviews)
                .WithOne()
                .HasForeignKey(r=>r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
            
            
            builder.HasData([
                new Product { Id = 1, Name = "Laptop", Price = 999.99m ,AvarageRating=4m},
                new Product { Id = 2, Name = "Smartphone", Price = 499.99m ,AvarageRating=4m},
                new Product { Id = 3, Name = "Tablet", Price = 299.99m , AvarageRating = 3m},
                new Product { Id = 4, Name = "Headphones", Price = 89.99m , AvarageRating = 0m},
                new Product { Id = 5, Name = "Smartwatch", Price = 199.99m , AvarageRating = 0m},
                ]);
         
        }
    }
}
