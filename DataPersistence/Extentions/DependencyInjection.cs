using DataPersistence.Repository;

namespace ControllerBasedAPI.Extentions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddService(this IServiceCollection services)
        {

            services.AddSingleton<ProductRepository>();

            return services;
        }
    }
}
