
using DomianLayer.Contracts;
using ECommerce_Project.CustomMiddleWares;
using ECommerce_Project.Extensions;
using ECommerce_Project.Factories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Persistance.Data;
using Persistance.Data.DataSeed;
using Persistance.Repositories;
using Service;
using ServiceAbstraction;
using Shared.ErrorModels;

namespace ECommerce_Project
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            #region Configure Services
            builder.Services.AddInfrastructureServices(builder.Configuration);
            builder.Services.AddCoreServices();
            builder.Services.AddJWTServices(builder.Configuration);
            builder.Services.AddPresentationServices();
            
            
            #endregion
            builder.Services.AddOpenApi();

            var app = builder.Build();
            
            await app.SeedDbAsync();


            // Configure the HTTP request pipeline.
            app.UseCustomMiddleWaresExceptions();
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
