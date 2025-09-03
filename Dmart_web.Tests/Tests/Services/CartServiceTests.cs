//using Dmart_web.Core.DTOs;
//using Dmart_web.Data.Repository;

//using Dmart_web.Service;

//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using Moq;
//using System.Threading.Tasks;

//namespace Dmart_web.Tests
//{
//    [TestClass]
//    public class CartServiceTests
//    {
//        private Mock<ICartRepository> _cartRepoMock;
//        private CartService _cartService;

//        [TestInitialize]
//        public void Setup()
//        {
//            _cartRepoMock = new Mock<ICartRepository>();
//            _cartService = new CartService(_cartRepoMock.Object);
//        }

//        [TestMethod]
//        public async Task AddToCart_ShouldCallRepository()
//        {
//            var cartDto = new CartDTO { ProductId = 1, Quantity = 2, CustomerId = "user123" }; 

//            _cartRepoMock.Setup(x => x.AddToCartAsync(It.IsAny<CartDTO>()))
//                         .Returns(Task.CompletedTask);

//            await _cartService.AddToCartAsync(cartDto);

//            _cartRepoMock.Verify(x => x.AddToCartAsync(It.IsAny<CartDTO>()), Times.Once);
//        }
//    }
//}
