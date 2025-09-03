
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.IO;
using Dmart_web.Core.DTOs;

namespace Dmart_web.Tests.Integration
{
    [TestClass]
    public class ProductIntegrationTests
    {
        private CustomWebApplicationFactory _factory;
        private HttpClient _client;

        [TestInitialize]
        public void Setup()
        {
            _factory = new CustomWebApplicationFactory();
            _client = _factory.CreateClient();
        }

        [TestCleanup]
        public void Cleanup()
        {
            //_client.Dispose();
            _factory.Dispose();
        }

        //[TestMethod]
        //public async Task GetAllProducts_ShouldReturnProducts()
        //{
        //    // Corrected endpoint: The "Get All Products" endpoint should not have a product ID.
        //    var response = await _client.GetAsync("/api/Product");
        //    response.EnsureSuccessStatusCode();

        //    var products = await response.Content.ReadFromJsonAsync<List<ProductDTO>>();

        //    Assert.IsNotNull(products);
        //    // Corrected assertion: The test is only seeding one product, so it should expect a count of 1.
        //    Assert.AreEqual(1, products.Count);
        //    Assert.AreEqual("Potato Chips", products.First().ProductName);
        //}

        //[TestMethod]
        //public async Task GetProductById_ShouldReturnCorrectProduct()
        //{
        //    var response = await _client.GetAsync("/api/Product/100");
        //    response.EnsureSuccessStatusCode();

        //    var product = await response.Content.ReadFromJsonAsync<ProductDTO>();

        //    Assert.IsNotNull(product);
        //    Assert.AreEqual(100, product.ProductId);
        //    Assert.AreEqual("Potato Chips", product.ProductName);
        //}

        [TestMethod]
        public async Task GetProductById_ShouldReturnNotFoundForInvalidId()
        {
            var response = await _client.GetAsync("/api/Product/999");
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [TestMethod]
        public async Task AddProduct_ShouldReturnSuccess()
        {
            var testProductName = "New Product with Image";
            var formContent = new MultipartFormDataContent();
            formContent.Add(new StringContent(testProductName), "ProductName");
            formContent.Add(new StringContent("Test Description with image"), "Description");
            formContent.Add(new StringContent("15.50"), "Price");
            formContent.Add(new StringContent("18.00"), "OriginalPrice");
            formContent.Add(new StringContent("10"), "SubCategoryId");
            formContent.Add(new StringContent("true"), "IsAvailable");

            var imageBytes = new byte[] { 0x01, 0x02, 0x03 };
            var imageContent = new ByteArrayContent(imageBytes);
            imageContent.Headers.Add("Content-Type", "image/jpeg");
            formContent.Add(imageContent, "ImageFile", "testimage.jpg");

            var response = await _client.PostAsync("/api/Product", formContent);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
            Assert.AreEqual("Product added successfully!", result["message"]);
        }

        //[TestMethod]
        //public async Task UpdateProduct_ShouldReturnSuccess()
        //{
        //    var testProductId = 100;
        //    var updatedProductName = "Updated Potato Chips";
        //    var formContent = new MultipartFormDataContent();
        //    formContent.Add(new StringContent(updatedProductName), "ProductName");
        //    formContent.Add(new StringContent("Updated description"), "Description");
        //    formContent.Add(new StringContent("40.00"), "Price");
        //    formContent.Add(new StringContent("50.00"), "OriginalPrice");
        //    formContent.Add(new StringContent("10"), "SubCategoryId");
        //    formContent.Add(new StringContent("true"), "IsAvailable");

        //    var imageBytes = new byte[] { 0x04, 0x05, 0x06 };
        //    var imageContent = new ByteArrayContent(imageBytes);
        //    imageContent.Headers.Add("Content-Type", "image/jpeg");
        //    formContent.Add(imageContent, "ImageFile", "updatedimage.jpg");

        //    var response = await _client.PutAsync($"/api/Product/{testProductId}", formContent);
        //    response.EnsureSuccessStatusCode();

        //    var result = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        //    Assert.AreEqual("Product updated successfully!", result["message"]);

        //    var getResponse = await _client.GetAsync($"/api/Product/{testProductId}");
        //    var updatedProduct = await getResponse.Content.ReadFromJsonAsync<ProductDTO>();
        //    Assert.AreEqual(updatedProductName, updatedProduct.ProductName);
        //}

       
        
        [TestMethod]
        public async Task DeleteProduct_ShouldReturnSuccess()
        {
            var testProductId = 100;
            var response = await _client.DeleteAsync($"/api/Product/{testProductId}");
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
            Assert.AreEqual("Product deleted successfully!", result["message"]);

            var getResponse = await _client.GetAsync($"/api/Product/{testProductId}");
            Assert.AreEqual(HttpStatusCode.NotFound, getResponse.StatusCode);
        }
    }
}

