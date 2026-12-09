using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using ProductClientApp.Models;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace ProductClientApp.Services
{
    public class ProductClientService
    {
        
        private readonly HttpClient _httpClient;

        public ProductClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public async Task<List<Product>> GetProductAll()
        {

            var response = await _httpClient.GetAsync("/Products");
            var responseText = await response.Content.ReadAsStringAsync();

            var responseData = JsonSerializer.Deserialize<List<Product>>(responseText, _jsonOptions);

            return responseData;
        }

        public async Task CreateProduct(Product product)
        {

            var response = await _httpClient.PutAsJsonAsync("/Products", product);

            return ;
        }

        public async Task Delete(int? id)
        {

            var response = await _httpClient.DeleteAsync($"/Products?productId={id}");

            return ;
        }

        public async Task<Product> GetProductById(int id)
        {

            var response = await _httpClient.GetAsync($"/Products/{id}");
            var responseText = await response.Content.ReadAsStringAsync();

            var responseData = JsonSerializer.Deserialize<Product>(responseText, _jsonOptions);

            return responseData;
        }


        public async Task Edit(Product product)
        {
            var response = await _httpClient.PatchAsJsonAsync("/Products", product);

            return ;
        }

        public async Task<List<Product>> SearchProducts(string? search, int? categoryId)  //не забыть добавить категорию в фильтр
        {

            var name = Uri.EscapeDataString(search ?? "");
            var response = await _httpClient.PostAsync($"/Products?Name={name}&categoryId={categoryId}", null);

            var responseText = await response.Content.ReadAsStringAsync();
            var responseData = JsonSerializer.Deserialize<List<Product>>(responseText, _jsonOptions);

            return responseData;

        }


        public async Task<List<Category>> GetCategoriesAll()
        {

            var response = await _httpClient.GetAsync("/Categories");
            var responseText = await response.Content.ReadAsStringAsync();

            var responseData = JsonSerializer.Deserialize<List<Category>>(responseText, _jsonOptions);

            return responseData;
        }

        public async Task<List<Category>> SearchCategories(string? search)
        {
            var response = await _httpClient.PostAsync($"/Categories?name={search}", null);
            var responseText = await response.Content.ReadAsStringAsync();
            
            var responseData = JsonSerializer.Deserialize<List<Category>>(responseText, _jsonOptions);
            
            return responseData;
        }


        public async Task<Category?> GetCategoryById(int id)
        {
            var response = await _httpClient.GetAsync($"/Categories/{id}");
            var responseText = await response.Content.ReadAsStringAsync();

            var responseData = JsonSerializer.Deserialize<Category>(responseText, _jsonOptions);
            
            return responseData;
        }


        public async Task CreateCategory(Category category)
        {
            var response = await _httpClient.PutAsJsonAsync("/Categories", category);
            
            return;
        }


        public async Task EditCategory(Category category)
        {
            var response = await _httpClient.PatchAsJsonAsync("/Categories", category);
            
            return;
        }

        public async Task DeleteCategory(int? id)
        {
            var response = await _httpClient.DeleteAsync($"/Categories?categoryId={id}");
            
            return;
        }

    }
}
