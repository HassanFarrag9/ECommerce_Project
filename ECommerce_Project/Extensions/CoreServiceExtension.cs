using DomianLayer.Contracts;
using Persistance.Repositories;
using Service;
using ServiceAbstraction;

namespace ECommerce_Project.Extensions
{
    public static class CoreServiceExtension
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection Services)
        {
           Services.AddScoped<IUnitOfWork, UnitOfWork>();
            Services.AddAutoMapper(x => x.AddProfile(new MappingProfiles()));
            Services.AddScoped<IServiceManager, ServiceManager>();
            Services.AddScoped<PictureUrlResolver>();
            Services.AddScoped<IBasketRepository, BasketRepository>();
            return Services;
        }
    }
}
