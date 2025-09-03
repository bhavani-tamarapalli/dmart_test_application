using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

// Replace these namespaces with the exact ones used in your project if different
using Dmart_web.Controllers;
using Dmart_web.Core.DTOs;
using Dmart_web.Core.Interfaces;

namespace Dmart_web.Tests.Tests.Controllers
{
    [TestClass]
    public class ProductControllerTests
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

            var mockCategoryService = new Mock<ICategoryService>(); // ProductController requires it in your project

            var controller = new ProductController(mockProductService.Object, mockCategoryService.Object);

            // Act
            var actionResult = await controller.GetAllProducts();
            var okResult = actionResult as OkObjectResult;

            // Assert
            Assert.IsNotNull(okResult, "Expected OkObjectResult");
            var products = okResult.Value as IEnumerable<ProductDTO>;
            Assert.IsNotNull(products);
            Assert.AreEqual(1, products.Count());
            Assert.AreEqual("Apple", products.First().ProductName);
        }

        [TestMethod]
        public async Task GetProductById_Should_Return_NotFound_When_Service_Returns_Null()
        {
            var mockProductService = new Mock<IProductService>();
            mockProductService.Setup(s => s.GetProductByIdAsync(999)).ReturnsAsync((ProductDTO)null);

            var mockCategoryService = new Mock<ICategoryService>();
            var controller = new ProductController(mockProductService.Object, mockCategoryService.Object);

            var result = await controller.GetProductById(999);

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public async Task GetProductById_Should_Return_Ok_When_Found()
        {
            var mockProductService = new Mock<IProductService>();
            mockProductService.Setup(s => s.GetProductByIdAsync(1))
                .ReturnsAsync(new ProductDTO { ProductId = 1, ProductName = "Apple", Price = 50 });

            var mockCategoryService = new Mock<ICategoryService>();
            var controller = new ProductController(mockProductService.Object, mockCategoryService.Object);

            var act = await controller.GetProductById(1);
            var ok = act as OkObjectResult;

            Assert.IsNotNull(ok);
            var dto = ok.Value as ProductDTO;
            Assert.AreEqual(1, dto.ProductId);
        }
    }
}

