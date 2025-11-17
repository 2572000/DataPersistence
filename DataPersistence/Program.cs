using DataPersistence.Controct;
using DataPersistence.Data;
using DataPersistence.Repositories;
using DataPersistence.Repository;
using Microsoft.EntityFrameworkCore;

namespace DataPersistence
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            var app = builder.Build();

            #region Applay Migration

            var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var dbContext = services.GetRequiredService<AppDbContext>();

            dbContext.Database.Migrate();


            #endregion

            app.MapControllers();

            app.Run();
        }
    }
}
