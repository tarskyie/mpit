using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace next_imm_news
{
    public class ProductsOrdersMgr
    {
        private string url = "http://127.0.0.1:8000";
        public async Task<List<ProductDto>> GetProducts()
        {
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(new Uri($"{url}/api/products"));
                try
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        return new List<ProductDto> { new ProductDto() { Title = "No products found" } };
                    }
                    List<ProductDto> products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
                    if (products == null)
                    {
                        return new List<ProductDto> { new ProductDto() { Title = "No products found" } };
                    }

                    return products;

                }
                catch (Exception ex)
                {
                    return new List<ProductDto> { new ProductDto() { Title = await response.Content.ReadAsStringAsync() } };

                }
            }
        }

        public async Task<string> GetCart(string accessToken)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
                HttpResponseMessage response = await client.GetAsync(new Uri($"{url}/api/cart/"));
                if (!response.IsSuccessStatusCode)
                {
                    return response.StatusCode.ToString();
                }
                return await response.Content.ReadAsStringAsync();
            }
        }
        public async Task<string> AddToCart(string accessToken, int productId)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
                };

                var content = JsonContent.Create(
                    new { product_id = productId },
                    options: options
                );

                HttpResponseMessage response = await client.PostAsync(
                    new Uri($"{url}/api/cart/add_item/"),
                    content
                );

                if (!response.IsSuccessStatusCode)
                {
                    return response.StatusCode.ToString();
                }
                return await response.Content.ReadAsStringAsync();
            }
        }
        // update quantity
        public async Task<string> UpdateCartItem(string accessToken, CartItemDto cartItemDto)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                var options = new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
                };
                var content = JsonContent.Create(
                    new { quantity = cartItemDto.Quantity },
                    options: options
                );
                HttpResponseMessage response = await client.PutAsync(
                    new Uri($"{url}/api/cart/{cartItemDto.Id}/update_item/"),
                    content
                );
                if (!response.IsSuccessStatusCode)
                {
                    return response.StatusCode.ToString();
                }
                return await response.Content.ReadAsStringAsync();
            }
        }
        public async Task<string> RemoveCartItem(string accessToken, int cartItemId)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                HttpResponseMessage response = await client.DeleteAsync(
                    new Uri($"{url}/api/cart/{cartItemId}/remove_item/")
                );
                if (!response.IsSuccessStatusCode)
                {
                    return response.StatusCode.ToString();
                }
                return await response.Content.ReadAsStringAsync();
            }
        }
    }

    public class ProductDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("image")]
        public string Image { get; set; }

        [JsonPropertyName("group")]
        public string Group { get; set; }

        [JsonPropertyName("price")]
        public float Price { get; set; }

        [JsonPropertyName("author")]
        public int Author { get; set; }
    }
    public class CartItemDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("product")]
        public ProductDto Product { get; set; }
        [JsonPropertyName("product_id")]
        public int? ProductId { get; set; }
        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }
        [JsonPropertyName("subtotal")]
        public decimal Subtotal { get; set; }
        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; }
        [JsonPropertyName("updated_at")]
        public string UpdatedAt { get; set; }
    }
}
