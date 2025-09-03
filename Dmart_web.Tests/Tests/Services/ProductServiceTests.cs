
using Dmart_web.Controllers;
using Dmart_web.Core.DTOs;
using Dmart_web.Core.Interfaces;
using Dmart_web.Core.Models;
using Dmart_web.Data.Repository;
using Dmart_web.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dmart_web.Tests.Services
{
    [TestClass]
    public class ProductServiceTests
    {
        [TestMethod]
        public async Task GetAllProducts_Should_Return_Ok_With_Products()
        {
            // Arrange
            var mockProductService = new Mock<IProductService>();
            mockProductService.Setup(s => s.GetAllProductsAsync())
                              .ReturnsAsync(new List<ProductDTO>
                              {
                          new ProductDTO { ProductId = 1, ProductName = "Apple", Price = 50 }
                              });

            var mockCategoryService = new Mock<ICategoryService>();

            var controller = new ProductController(mockProductService.Object, mockCategoryService.Object);

            // Act
            var result = await controller.GetAllProducts() as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            var products = result.Value as IEnumerable<ProductDTO>;
            Assert.AreEqual(1, products.Count());
            Assert.AreEqual("Apple", products.First().ProductName);
        }

    }
}