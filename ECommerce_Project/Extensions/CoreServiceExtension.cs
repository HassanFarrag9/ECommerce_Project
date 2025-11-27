using DomianLayer.Contracts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Persistance.Repositories;
using Service;
using ServiceAbstraction;
using System.Text;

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
            Services.AddScoped<OrderItemPictureUrlResolver>();
            return Services;
        }
        public static IServiceCollection AddJWTServices(this IServiceCollection Services,IConfiguration Configuration)
        {
            Services.AddAuthentication(Config =>
            {
                Config.DefaultAuthenticateScheme=JwtBearerDefaults.AuthenticationScheme;
                Config.DefaultChallengeScheme=JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters=new TokenValidationParameters()
                {
                    ValidateIssuer= true,
                    ValidIssuer=Configuration["JWTOptions:Issuer"],
                    ValidateAudience= true,
                    ValidAudience=Configuration["JWTOptions:Audience"],
                    ValidateLifetime=true,
                    IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["JWTOptions:SecretKey"]))
                };
            });
            return Services;
        }
    }
}
