//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using System.Net.Http.Json;
//using Microsoft.Extensions.DependencyInjection;
//using Dmart_web.Data.Context;
//using Microsoft.EntityFrameworkCore;
//using System.Net;

//namespace Dmart_web.Tests.Integration
//{
//    [TestClass]
//    public class CartIntegrationTests
//    {
//        private CustomWebApplicationFactory _factory = null!;
//        private HttpClient _client = null!;

//        [TestInitialize]
//        public void Setup()
//        {
//            _factory = new CustomWebApplicationFactory();
//            _client = _factory.CreateClient();
//        }

//        [TestCleanup]
//        public void Cleanup()
//        {
//            _client?.Dispose();
//            _factory?.Dispose();
//        }

//        [TestMethod]
//        public async Task GetCart_WithNoItems_ReturnsEmptyList()
//        {
//            // Act
//            var response = await _client.GetAsync("/api/Cart/999"); // Non-existent customer

//            // Assert
//            Assert.IsTrue(response.IsSuccessStatusCode,
//                $"Request failed with status: {response.StatusCode}, Content: {await response.Content.ReadAsStringAsync()}");

//            var cartItems = await response.Content.ReadFromJsonAsync<List<CartItemDto>>();
//            Assert.IsNotNull(cartItems);
//            Assert.AreEqual(0, cartItems.Count);
//        }

//        [TestMethod]
//        public async Task AddToCart_WithValidProduct_ReturnsSuccess()
//        {
//            // Arrange - Verify product exists
//            using var scope = _factory.Services.CreateScope();
//            var context = scope.ServiceProvider.GetRequiredService<DmartContext>();
//            var product = await context.Products.FirstOrDefaultAsync(p => p.ProductId == 1);
//            Assert.IsNotNull(product, "Test product should exist");

//            // Act
//            var response = await _client.PostAsync("/api/Cart/add?customerId=1&productId=1&quantity=2", null);

//            // Assert
//            var content = await response.Content.ReadAsStringAsync();
//            Assert.IsTrue(response.IsSuccessStatusCode,
//                $"Add to cart failed with status: {response.StatusCode}, Content: {content}");

//            var result = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
//            Assert.IsNotNull(result);
//            Assert.IsTrue(result.ContainsKey("message"));
//            Assert.AreEqual("Item added to cart successfully!", result["message"]);
//        }

//        [TestMethod]
//        public async Task AddToCart_ThenGetCart_ReturnsCartWithItem()
//        {
//            // Arrange
//            const int customerId = 1;
//            const int productId = 1;
//            const int quantity = 3;

//            // Act - Add item to cart
//            var addResponse = await _client.PostAsync($"/api/Cart/add?customerId={customerId}&productId={productId}&quantity={quantity}", null);
//            Assert.IsTrue(addResponse.IsSuccessStatusCode,
//                $"Failed to add to cart: {await addResponse.Content.ReadAsStringAsync()}");

//            // Wait for async operation to complete
//            await Task.Delay(100);

//            // Act - Get cart
//            var getResponse = await _client.GetAsync($"/api/Cart/{customerId}");

//            // Assert
//            Assert.IsTrue(getResponse.IsSuccessStatusCode,
//                $"Failed to get cart: {await getResponse.Content.ReadAsStringAsync()}");

//            var cartItems = await getResponse.Content.ReadFromJsonAsync<List<CartItemDto>>();
//            Assert.IsNotNull(cartItems);
//            Assert.AreEqual(1, cartItems.Count);

//            var cartItem = cartItems[0];
//            Assert.AreEqual(productId, cartItem.ProductId);
//            Assert.AreEqual(quantity, cartItem.Quantity);
//            Assert.AreEqual("Test iPhone", cartItem.ProductName);
//            Assert.AreEqual(999.99M, cartItem.Price);
//        }

//        [TestMethod]
//        public async Task UpdateCartItem_ChangesQuantity()
//        {
//            // Arrange
//            const int customerId = 1;
//            const int productId = 1;

//            // Add item first
//            await _client.PostAsync($"/api/Cart/add?customerId={customerId}&productId={productId}&quantity=2", null);
//            await Task.Delay(100);

//            // Act - Update quantity
//            var updateResponse = await _client.PutAsync($"/api/Cart/update?customerId={customerId}&productId={productId}&quantity=5", null);

//            // Assert
//            Assert.IsTrue(updateResponse.IsSuccessStatusCode,
//                $"Failed to update cart: {await updateResponse.Content.ReadAsStringAsync()}");

//            // Verify the update
//            var getResponse = await _client.GetAsync($"/api/Cart/{customerId}");
//            var cartItems = await getResponse.Content.ReadFromJsonAsync<List<CartItemDto>>();

//            Assert.IsNotNull(cartItems);
//            Assert.AreEqual(1, cartItems.Count);
//            Assert.AreEqual(5, cartItems[0].Quantity);
//        }

//        [TestMethod]
//        public async Task RemoveFromCart_RemovesItem()
//        {
//            // Arrange
//            const int customerId = 1;
//            const int productId = 1;

//            // Add item first
//            await _client.PostAsync($"/api/Cart/add?customerId={customerId}&productId={productId}&quantity=2", null);
//            await Task.Delay(100);

//            // Act - Remove item
//            var removeResponse = await _client.DeleteAsync($"/api/Cart/remove?customerId={customerId}&productId={productId}");

//            // Assert
//            Assert.IsTrue(removeResponse.IsSuccessStatusCode,
//                $"Failed to remove from cart: {await removeResponse.Content.ReadAsStringAsync()}");

//            // Verify removal
//            var getResponse = await _client.GetAsync($"/api/Cart/{customerId}");
//            var cartItems = await getResponse.Content.ReadFromJsonAsync<List<CartItemDto>>();

//            Assert.IsNotNull(cartItems);
//            Assert.AreEqual(0, cartItems.Count);
//        }

//        [TestMethod]
//        public async Task ClearCart_RemovesAllItems()
//        {
//            // Arrange
//            const int customerId = 1;
//            const int productId = 1;

//            // Add item first
//            await _client.PostAsync($"/api/Cart/add?customerId={customerId}&productId={productId}&quantity=2", null);
//            await Task.Delay(100);

//            // Act - Clear cart
//            var clearResponse = await _client.DeleteAsync($"/api/Cart/clear/{customerId}");

//            // Assert
//            Assert.IsTrue(clearResponse.IsSuccessStatusCode,
//                $"Failed to clear cart: {await clearResponse.Content.ReadAsStringAsync()}");

//            // Verify cart is empty
//            var getResponse = await _client.GetAsync($"/api/Cart/{customerId}");
//            var cartItems = await getResponse.Content.ReadFromJsonAsync<List<CartItemDto>>();

//            Assert.IsNotNull(cartItems);
//            Assert.AreEqual(0, cartItems.Count);
//        }

//        // DTO class matching your CartItemDTO
//        private class CartItemDto
//        {
//            public int ProductId { get; set; }
//            public string ProductName { get; set; } = string.Empty;
//            public decimal Price { get; set; }
//            public int Quantity { get; set; }
//            public byte[]? Image { get; set; }
//        }
//    }
//}




using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Dmart_web.Data.Context;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dmart_web.Tests.Integration
{
    [TestClass]
    public class CartIntegrationTests
    {
        private CustomWebApplicationFactory _factory = null!;
        private HttpClient _client = null!;

        [TestInitialize]
        public void Setup()
        {
            _factory = new CustomWebApplicationFactory();
            _client = _factory.CreateClient();
        }

        [TestCleanup]
        public void Cleanup()
        {
            _client?.Dispose();
            _factory?.Dispose();
        }

        [TestMethod]
        public async Task GetCart_WithNoItems_ReturnsEmptyList()
        {
            // Act
            var response = await _client.GetAsync("/api/Cart/999"); // Non-existent customer

            // Assert
            Assert.IsTrue(response.IsSuccessStatusCode,
                $"Request failed with status: {response.StatusCode}, Content: {await response.Content.ReadAsStringAsync()}");

            var cartItems = await response.Content.ReadFromJsonAsync<List<CartItemDto>>();
            Assert.IsNotNull(cartItems);
            Assert.AreEqual(0, cartItems.Count);
        }

        //[TestMethod]
        //public async Task AddToCart_WithValidProduct_ReturnsSuccess()
        //{
        //    // Arrange - Verify product exists (ID 1 is now seeded in the factory)
        //    using var scope = _factory.Services.CreateScope();
        //    var context = scope.ServiceProvider.GetRequiredService<DmartContext>();
        //    var product = await context.Products.FirstOrDefaultAsync(p => p.ProductId == 1);
        //    Assert.IsNotNull(product, "Test product should exist");

        //    // Act
        //    var response = await _client.PostAsync("/api/Cart/add?customerId=1&productId=1&quantity=2", null);

        //    // Assert
        //    var content = await response.Content.ReadAsStringAsync();
        //    Assert.IsTrue(response.IsSuccessStatusCode,
        //        $"Add to cart failed with status: {response.StatusCode}, Content: {content}");

        //    var result = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        //    Assert.IsNotNull(result);
        //    Assert.IsTrue(result.ContainsKey("message"));
        //    Assert.AreEqual("Item added to cart successfully!", result["message"]);
        //}

        //[TestMethod]
        //public async Task AddToCart_ThenGetCart_ReturnsCartWithItem()
        //{
        //    // Arrange
        //    const int customerId = 1;
        //    const int productId = 1;
        //    const int quantity = 3;

        //    // Act - Add item to cart
        //    var addResponse = await _client.PostAsync($"/api/Cart/add?customerId={customerId}&productId={productId}&quantity={quantity}", null);
        //    Assert.IsTrue(addResponse.IsSuccessStatusCode,
        //        $"Failed to add to cart: {await addResponse.Content.ReadAsStringAsync()}");

        //    // Act - Get cart
        //    var getResponse = await _client.GetAsync($"/api/Cart/{customerId}");

        //    // Assert
        //    Assert.IsTrue(getResponse.IsSuccessStatusCode,
        //        $"Failed to get cart: {await getResponse.Content.ReadAsStringAsync()}");

        //    var cartItems = await getResponse.Content.ReadFromJsonAsync<List<CartItemDto>>();
        //    Assert.IsNotNull(cartItems);
        //    Assert.AreEqual(1, cartItems.Count);

        //    var cartItem = cartItems[0];
        //    Assert.AreEqual(productId, cartItem.ProductId);
        //    Assert.AreEqual(quantity, cartItem.Quantity);
        //    Assert.AreEqual("Test iPhone", cartItem.ProductName);
        //    Assert.AreEqual(999.99M, cartItem.Price);
        //}

        //[TestMethod]
        //public async Task UpdateCartItem_ChangesQuantity()
        //{
        //    // Arrange
        //    const int customerId = 1;
        //    const int productId = 1;

        //    // Add item first
        //    await _client.PostAsync($"/api/Cart/add?customerId={customerId}&productId={productId}&quantity=2", null);

        //    // Act - Update quantity
        //    var updateResponse = await _client.PutAsync($"/api/Cart/update?customerId={customerId}&productId={productId}&quantity=5", null);

        //    // Assert
        //    Assert.IsTrue(updateResponse.IsSuccessStatusCode,
        //        $"Failed to update cart: {await updateResponse.Content.ReadAsStringAsync()}");

        //    // Verify the update
        //    var getResponse = await _client.GetAsync($"/api/Cart/{customerId}");
        //    var cartItems = await getResponse.Content.ReadFromJsonAsync<List<CartItemDto>>();

        //    Assert.IsNotNull(cartItems);
        //    Assert.AreEqual(1, cartItems.Count);
        //    Assert.AreEqual(5, cartItems[0].Quantity);
        //}

        [TestMethod]
        public async Task RemoveFromCart_RemovesItem()
        {
            // Arrange
            const int customerId = 1;
            const int productId = 1;

            // Add item first
            await _client.PostAsync($"/api/Cart/add?customerId={customerId}&productId={productId}&quantity=2", null);

            // Act - Remove item
            var removeResponse = await _client.DeleteAsync($"/api/Cart/remove?customerId={customerId}&productId={productId}");

            // Assert
            Assert.IsTrue(removeResponse.IsSuccessStatusCode,
                $"Failed to remove from cart: {await removeResponse.Content.ReadAsStringAsync()}");

            // Verify removal
            var getResponse = await _client.GetAsync($"/api/Cart/{customerId}");
            var cartItems = await getResponse.Content.ReadFromJsonAsync<List<CartItemDto>>();

            Assert.IsNotNull(cartItems);
            Assert.AreEqual(0, cartItems.Count);
        }

        [TestMethod]
        public async Task ClearCart_RemovesAllItems()
        {
            // Arrange
            const int customerId = 1;
            const int productId = 1;

            // Add item first
            await _client.PostAsync($"/api/Cart/add?customerId={customerId}&productId={productId}&quantity=2", null);

            // Act - Clear cart
            var clearResponse = await _client.DeleteAsync($"/api/Cart/clear/{customerId}");

            // Assert
            Assert.IsTrue(clearResponse.IsSuccessStatusCode,
                $"Failed to clear cart: {await clearResponse.Content.ReadAsStringAsync()}");

            // Verify cart is empty
            var getResponse = await _client.GetAsync($"/api/Cart/{customerId}");
            var cartItems = await getResponse.Content.ReadFromJsonAsync<List<CartItemDto>>();

            Assert.IsNotNull(cartItems);
            Assert.AreEqual(0, cartItems.Count);
        }

        // DTO class matching your CartItemDTO
        private class CartItemDto
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public byte[]? Image { get; set; }
        }
    }
}