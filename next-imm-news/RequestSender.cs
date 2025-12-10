using System;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace next_imm_news
{
    public class RequestSender
    {
        private string url = "http://127.0.0.1:8000";
        public async Task<string> FetchNews(string key)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", key);
                try
                {
                    HttpResponseMessage response = await client.GetAsync(new Uri($"{url}/api/news/"));
                    if (!response.IsSuccessStatusCode)
                    {
                        return await response.Content.ReadAsStringAsync();
                    }
                    string data = await response.Content.ReadAsStringAsync();
                    return data;
                }
                catch (Exception ex)
                {
                    return "Exception: " + ex;
                }
            }
        }
        public async Task<string> FetchVideos()
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(new Uri($"{url}/api/videos/"));
                    if (!response.IsSuccessStatusCode)
                    {
                        return await response.Content.ReadAsStringAsync();
                    }
                    string data = await response.Content.ReadAsStringAsync();
                    return data;
                }
                catch (Exception ex)
                {
                    return "Exception: " + ex;
                }
            }
        }
        public async Task<string> RequestLogin(string email, string password)
        {
            LoginPayloadDto payload = new LoginPayloadDto
            {
                Username = email,
                Password = password
            };
            string jsonPayload = JsonSerializer.Serialize(payload);

            using (HttpClient client = new HttpClient())
            {
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                try
                {
                    HttpResponseMessage response = await client.PostAsync(new Uri($"{url}/api/auth/jwt/create/"), content);

                    if (response.IsSuccessStatusCode)
                    {
                        var data = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
                        return data.Access;
                    }
                    return "bad";
                }
                catch (Exception ex)
                {
                    return "Exception" + ex.ToString();
                }
            }
        }
        public async Task<bool> RequestRegister(string email, string password)
        {
            RegisterPayloadDto payload = new RegisterPayloadDto
            {
                Username = email,
                Email = email,
                Password = password,
                RePassword = password
            };
            string jsonPayload = JsonSerializer.Serialize(payload);

            using (HttpClient client = new HttpClient())
            {
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                try
                {
                    HttpResponseMessage response = await client.PostAsync(new Uri($"{url}/api/auth/users/"), content);
                    //response.EnsureSuccessStatusCode();

                    if (response.IsSuccessStatusCode)
                    {
                        return true;
                    }
                    return false;
                }
                catch
                {
                    return false;
                }
            }
        }
        public class LoginPayloadDto
        {
            [JsonPropertyName("username")]
            public string Username { get; set; }
            [JsonPropertyName("password")]
            public string Password { get; set; }
        }
        public class RegisterPayloadDto
        {
            [JsonPropertyName("email")]
            public string Email { get; set; }
            [JsonPropertyName("username")]
            public string Username { get; set; }
            [JsonPropertyName("password")]
            public string Password { get; set; }
            [JsonPropertyName("re_password")]
            public string RePassword { get; set; }
        }
        public class LoginResponseDto
        {
            [JsonPropertyName("refresh")]
            public string Refresh { get; set; }
            [JsonPropertyName("access")]
            public string Access { get; set; }
        }
    }
}
