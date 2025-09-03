//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using Moq;
//using System.Threading.Tasks;
//using Dmart_web.Controllers;

//using Dmart_web.Core.DTOs;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Identity.Data;

//namespace Dmart_web.Tests
//{
//    [TestClass]
//    public class AuthControllerTests
//    {
//        private Mock<IAuthService> _authServiceMock;
//        private AuthController _controller;

//        [TestInitialize]
//        public void Setup()
//        {
//            _authServiceMock = new Mock<IAuthService>();
//            _controller = new AuthController(_authServiceMock.Object);
//        }

//        [TestMethod]
//        public async Task Login_ShouldReturnOk_WhenValidUser()
//        {
//            var request = new LoginRequest { Email = "test@test.com", Password = "1234" }; // ✅ Use correct props
//            var response = new AuthResponse { Token = "fake-jwt" };

//            _authServiceMock.Setup(x => x.LoginAsync(It.IsAny<LoginRequest>()))
//                            .ReturnsAsync(response);

//            var result = await _controller.Login(request);

//            var okResult = result as OkObjectResult;
//            Assert.IsNotNull(okResult);
//            Assert.AreEqual(200, okResult.StatusCode);
//        }
//    }
//}

