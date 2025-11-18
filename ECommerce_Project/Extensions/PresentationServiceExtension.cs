using ECommerce_Project.Factories;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_Project.Extensions
{
    public static class PresentationServiceExtension
    {
        public static IServiceCollection AddPresentationServices(this IServiceCollection Services)
        {
            Services.AddControllers();
            Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory= APIResponseFactory.GenerateApiValidationErrorResponse;

            });
            return Services;
        }

    }
}
