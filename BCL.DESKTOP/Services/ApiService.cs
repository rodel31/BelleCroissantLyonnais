using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using BCL.Shared.Models;
using Newtonsoft.Json;

namespace BelleCroissantLyonnais.Desktop.Services
{
    public class ApiService
    {
        private readonly HttpClient _client;
        private const string BaseUrl = "http://localhost:5000";

        public ApiService()
        {
            _client = new HttpClient();
            var credentials = Convert.ToBase64String(
                Encoding.UTF8.GetBytes("staff:BCLyon2024"));
            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);
        }

        // ─── Products ───────────────────────────────────────────

        public async Task<List<Product>> GetProductsAsync()
        {
            try
            {
                var resp = await _client.GetStringAsync($"{BaseUrl}/api/products");
                return JsonConvert.DeserializeObject<List<Product>>(resp) ?? new();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetProducts error: {ex.Message}");
                return new();
            }
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            try
            {
                var resp = await _client.GetStringAsync($"{BaseUrl}/api/products/{id}");
                return JsonConvert.DeserializeObject<Product>(resp);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetProductById error: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> CreateProductAsync(Product product)
        {
            try
            {
                var json = new StringContent(
                    JsonConvert.SerializeObject(product),
                    Encoding.UTF8,
                    "application/json");
                var resp = await _client.PostAsync($"{BaseUrl}/api/products", json);
                return resp.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CreateProduct error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            try
            {
                var json = new StringContent(
                    JsonConvert.SerializeObject(product),
                    Encoding.UTF8,
                    "application/json");
                var resp = await _client.PutAsync(
                    $"{BaseUrl}/api/products/{product.ProductId}", json);
                return resp.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateProduct error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            try
            {
                var resp = await _client.DeleteAsync($"{BaseUrl}/api/products/{id}");
                return resp.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DeleteProduct error: {ex.Message}");
                return false;
            }
        }

        // ─── Customers ──────────────────────────────────────────

        public async Task<List<Customer>> GetCustomersAsync()
        {
            try
            {
                var resp = await _client.GetStringAsync($"{BaseUrl}/api/customers");
                return JsonConvert.DeserializeObject<List<Customer>>(resp) ?? new();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetCustomers error: {ex.Message}");
                return new();
            }
        }

        // ─── Orders ─────────────────────────────────────────────

        public async Task<List<Order>> GetOrdersAsync()
        {
            try
            {
                var resp = await _client.GetStringAsync($"{BaseUrl}/api/orders");
                return JsonConvert.DeserializeObject<List<Order>>(resp) ?? new();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetOrders error: {ex.Message}");
                return new();
            }
        }

        public async Task<Order?> GetOrderByIdAsync(int id)
        {
            try
            {
                var resp = await _client.GetStringAsync($"{BaseUrl}/api/orders/{id}");
                return JsonConvert.DeserializeObject<Order>(resp);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetOrderById error: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> CreateOrderAsync(Order order)
        {
            try
            {
                var json = new StringContent(
                    JsonConvert.SerializeObject(order),
                    Encoding.UTF8,
                    "application/json");
                var resp = await _client.PostAsync($"{BaseUrl}/api/orders", json);
                return resp.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CreateOrder error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            try
            {
                var endpoint = status.ToLower() switch
                {
                    "completed" => "complete",
                    "cancelled" => "cancel",
                    _ => status.ToLower()
                };
                var resp = await _client.PutAsync(
                    $"{BaseUrl}/api/orders/{orderId}/{endpoint}", null);
                return resp.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateOrderStatus error: {ex.Message}");
                return false;
            }
        }
    }
}



//using Newtonsoft.Json;
//using System.Net.Http;
//using System.Windows.Controls;
//using BCL.Shared.Models;

//public class ApiService
//{
//    private readonly HttpClient _client;
//    private const string BaseUrl = "http://localhost:5000";

//    public ApiService()
//    {
//        _client = new HttpClient();
//        var credentials = Convert.ToBase64String(
//            System.Text.Encoding.UTF8.GetBytes("staff:BCLyon2024"));
//        _client.DefaultRequestHeaders.Authorization =
//            new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);
//    }

//    public async Task<List<Product>> GetProductsAsync()
//    {
//        var resp = await _client.GetStringAsync($"{BaseUrl}/api/products");
//        return JsonConvert.DeserializeObject<List<Product>>(resp) ?? new();
//    }

//    public async Task<bool> CreateProductAsync(Product p)
//    {
//        var json = new StringContent(JsonConvert.SerializeObject(p),
//            System.Text.Encoding.UTF8, "application/json");
//        var resp = await _client.PostAsync($"{BaseUrl}/api/products", json);
//        return resp.IsSuccessStatusCode;
//    }

//    public async Task<bool> UpdateProductAsync(Product p)
//    {
//        var json = new StringContent(JsonConvert.SerializeObject(p),
//            System.Text.Encoding.UTF8, "application/json");
//        var resp = await _client.PutAsync($"{BaseUrl}/api/products/{p.ProductId}", json);
//        return resp.IsSuccessStatusCode;
//    }

//    public async Task<bool> DeleteProductAsync(int id)
//    {
//        var resp = await _client.DeleteAsync($"{BaseUrl}/api/products/{id}");
//        return resp.IsSuccessStatusCode;
//    }

//    public async Task<List<Order>> GetOrdersAsync()
//    {
//        var resp = await _client.GetStringAsync($"{BaseUrl}/api/orders");
//        return JsonConvert.DeserializeObject<List<Order>>(resp) ?? new();
//    }

//    public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
//    {
//        var endpoint = status.ToLower() == "completed" ? "complete" : "cancel";
//        var resp = await _client.PutAsync(
//            $"{BaseUrl}/api/orders/{orderId}/{endpoint}", null);
//        return resp.IsSuccessStatusCode;
//    }
//}
