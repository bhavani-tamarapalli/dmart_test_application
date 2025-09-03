
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Dmart_web.Data.Context;
using Dmart_web.Core.Models;
using System.Linq;
using System;
using System.IO;

namespace Dmart_web.Tests.Integration
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseContentRoot(Directory.GetCurrentDirectory());

            builder.ConfigureServices(services =>
            {
                var dbContexts = services
                    .Where(d => d.ServiceType == typeof(DbContextOptions<DmartContext>))
                    .ToList();
                foreach (var dbContext in dbContexts)
                {
                    services.Remove(dbContext);
                }

                var dbContextServices = services
                    .Where(d => d.ServiceType.Name.Contains("DmartContext") ||
                                d.ServiceType.Name.Contains("DbContextOptions"))
                    .ToList();
                foreach (var dbContextService in dbContextServices)
                {
                    services.Remove(dbContextService);
                }

                services.AddDbContext<DmartContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid().ToString());
                });

                var sp = services.BuildServiceProvider();

                using (var scope = sp.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<DmartContext>();
                    db.Database.EnsureCreated();

                    // Corrected seeding logic. Adds all entities at once and saves them.
                    if (!db.Products.Any())
                    {
                        var category = new Category { CategoryId = 1, Name = "Groceries" };
                        var subCategory = new SubCategory { SubCategoryId = 10, Name = "Snacks", CategoryId = category.CategoryId };
                        var product = new Product
                        {
                            ProductId = 100,
                            ProductName = "Potato Chips",
                            Description = "Crunchy potato chips",
                            OriginalPrice = 50.00M,
                            DiscountPrice = 45.00M,
                            Price = 45.00M,
                            IsAvailable = true,
                            Image = new byte[] { 0x01, 0x02, 0x03 },
                            SubCategoryId = subCategory.SubCategoryId
                        };

                        db.Categories.Add(category);
                        db.SubCategories.Add(subCategory);
                        db.Products.Add(product);
                        db.SaveChanges(); // Persist all changes to the database
                    }
                }
            });
        }
    }
}
