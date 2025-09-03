using Microsoft.VisualStudio.TestTools.UnitTesting;

using Dmart_web.Controllers;
using Dmart_web.Core.Interfaces;
using Dmart_web.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Dmart_web.Tests.Tests.Controllers
{
    [TestClass]
    public class CartControllerTests
    {
        private Mock<ICartService> _mockCartService;
        private CartController _controller;

        [TestInitialize]
        public void Setup()
        {
            _mockCartService = new Mock<ICartService>();
            _controller = new CartController(_mockCartService.Object);
        }
        [TestMethod]
        public async Task AddToCart_ShouldReturnOk_WhenCartAdded()
        {
            // Arrange
            int customerId = 123;
            int productId = 1;
            int quantity = 2;

            _mockCartService
                .Setup(s => s.AddToCartAsync(customerId, productId, quantity))
                .Returns(Task.FromResult(true));

            // Act
            var result = await _controller.AddToCart(customerId, productId, quantity);

            // Assert
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);
        }


    }
}

