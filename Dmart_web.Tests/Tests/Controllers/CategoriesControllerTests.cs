//using Dmart_web.Controllers;
//using Dmart_web.Core.DTOs;
//using Dmart_web.Core.Interfaces;

//using Microsoft.AspNetCore.Mvc;
//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using Moq;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace Dmart_web.Tests
//{
//    [TestClass]
//    public class CategoriesControllerTests
//    {
//        private Mock<ICategoryService> _categoryServiceMock;
//        private CategoriesController _controller;

//        [TestInitialize]
//        public void Setup()
//        {
//            _categoryServiceMock = new Mock<ICategoryService>();
//            _controller = new CategoriesController(_categoryServiceMock.Object);
//        }

//        [TestMethod]
//        public async Task GetAllCategories_ShouldReturnOk_WithCategories()
//        {
//            var categories = new List<CategoryDTO>
//            {
//                new CategoryDTO { Name = "Groceries" },
//                new CategoryDTO {  Name = "Electronics" }
//            };

//            _categoryServiceMock.Setup(x => x.GetAllCategoriesAsync())
//                                .ReturnsAsync(categories);

//            var result = await _controller.GetAllCategories();

//            var okResult = result as OkObjectResult;
//            Assert.IsNotNull(okResult);
//            Assert.AreEqual(200, okResult.StatusCode);
//        }
//    }
//}
