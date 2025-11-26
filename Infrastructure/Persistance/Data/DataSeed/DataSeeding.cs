using DomianLayer.Contracts;
using DomianLayer.Models.IdentityModule;
using DomianLayer.Models.OrderModule;
using DomianLayer.Models.ProductModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistance.Data.DataSeed
{
    public class DataSeeding(StoreDbContext _dbContext,UserManager<ApplicationUser> _userManager,RoleManager<IdentityRole> _roleManager) : IDataSeeding
    {
        public async Task DataSeedAsync()
        {
            var PendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();
            if (PendingMigrations.Any())
            {
                await _dbContext.Database.MigrateAsync();
            }
            //-------------------------------------
            #region DataSeed
            #region ProductBrands
            if (!_dbContext.ProductBrands.Any())
            {
                var BrandsData = File.OpenRead(@"..\Infrastructure\Persistance\Data\DataSeed\brands.json");
                var Brands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(BrandsData);
                if (Brands is not null && Brands.Any())
                {
                  await _dbContext.ProductBrands.AddRangeAsync(Brands);
                }
            }
            #endregion
            #region ProductTypes
            if (!_dbContext.ProductTypes.Any())
            {
                var TypesData = File.OpenRead(@"..\Infrastructure\Persistance\Data\DataSeed\types.json");
                var Types = await JsonSerializer.DeserializeAsync<List<ProductType>>(TypesData);
                if (Types is not null && Types.Any())
                {
                  await  _dbContext.ProductTypes.AddRangeAsync(Types);
                }
            }
            #endregion
            #region Product
            if (!_dbContext.Products.Any())
            {
                var ProductsData = File.OpenRead(@"..\Infrastructure\Persistance\Data\DataSeed\products.json");
                var Products = await JsonSerializer.DeserializeAsync<List<Product>>(ProductsData);
                if (Products is not null && Products.Any())
                {
                  await  _dbContext.Products.AddRangeAsync(Products);
                }
            }
            #endregion
            #region DeliveryMethod
            if (!_dbContext.DeliveryMethods.Any())
            {
                var DeliveryData = File.OpenRead(@"..\Infrastructure\Persistance\Data\DataSeed\delivery.json");
                var Methods = await JsonSerializer.DeserializeAsync<List<DeliveryMethod>>(DeliveryData);
                if (Methods is not null && Methods.Any())
                {
                    await _dbContext.DeliveryMethods.AddRangeAsync(Methods);
                }
            }
            #endregion
            await _dbContext.SaveChangesAsync();
            #endregion

        }

        public  async Task IdentityDataSeed()
        {
            try
            {
                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }
                if (!_userManager.Users.Any())
                {
                    var User1 = new ApplicationUser()
                    {
                        Email="Mohamed@gmail.com",
                        DisplayName="Mohamed Ali",
                        PhoneNumber="123456789",
                        UserName="MohamedAli",
                        EmailConfirmed=true
                    };
                    var User2 = new ApplicationUser()
                    {
                        Email="Salma@gmail.com",
                        DisplayName="Salma Ali",
                        PhoneNumber="123456789",
                        UserName="SalmaAli",
                        EmailConfirmed=true
                    };
                    await _userManager.CreateAsync(User1, "P@ssw0rd");
                    await _userManager.CreateAsync(User2, "P@ssw0rd");
                    //---------------------------
                    await _userManager.AddToRoleAsync(User1, "Admin");
                    await _userManager.AddToRoleAsync(User2, "SuperAdmin");

                }
            }
            catch (Exception ex)
            {
                throw;
            }

        }
    }
}
