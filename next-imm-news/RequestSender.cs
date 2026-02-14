using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace next_imm_news
{
    public class RequestSender
    {
        public string url = "https://tutorland.onrender.com";
        private readonly HttpClient client;
        private string? accessToken;

        public RequestSender()
        {
            client = new HttpClient();
        }

        private void SetAuthHeader()
        {
            if (!string.IsNullOrEmpty(accessToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);
            }
        }

        // ============================
        // LOGIN
        // ============================
        public async Task<string> RequestLogin(string username, string password)
        {
            var payload = new LoginPayloadDto
            {
                Username = username,
                Password = password
            };

            var healthcheck = await client.GetAsync($"{url}/health/");
            //return healthcheck.IsSuccessStatusCode ? "API is healthy" : "API is not healthy";

            if (!healthcheck.IsSuccessStatusCode)
                return "API is not healthy";

            var response = await client.PostAsJsonAsync($"{url}/api/token/", payload);

            if (!response.IsSuccessStatusCode)
                return $"Login failed.\r\nPayload:{JsonSerializer.Serialize(payload)}\r\nResponse:{response.ToString()}";

            var data = await response.Content.ReadFromJsonAsync<LoginResponseDto>();

            accessToken = data?.Access;
            if (accessToken != null)
            {
                var refreshToken = data.Refresh;
                return $"{accessToken},{refreshToken}";
            }
            return "notoken";
        }

        // ============================
        // REGISTER (added role support)
        // ============================
        public async Task<bool> RequestRegister(string username, string email, string password, string role)
        {
            var payload = new RegisterPayloadDto
            {
                Username = username,
                Email = email,
                Password = password,
                RePassword = password,
                Role = role
            };

            var response = await client.PostAsJsonAsync($"{url}/auth/users/", payload);
            return response.IsSuccessStatusCode;
        }

        // ============================
        // STUDENT PROFILE
        // ============================

        public async Task<StudentProfileDto?> GetStudentProfile()
        {
            SetAuthHeader();
            return await client.GetFromJsonAsync<StudentProfileDto>($"{url}/api/profile/student/");
        }

        public async Task<bool> UpdateStudentProfile(string firstName, string lastName, string gradeLevel)
        {
            SetAuthHeader();

            var payload = new StudentProfileUpdateDto
            {
                FirstName = firstName,
                LastName = lastName,
                GradeLevel = gradeLevel
            };

            var response = await client.PostAsJsonAsync($"{url}/api/profile/student/", payload);
            return response.IsSuccessStatusCode;
        }

        // ============================
        // TUTOR PROFILE
        // ============================

        public async Task<TutorProfileDto?> GetTutorProfile()
        {
            SetAuthHeader();
            return await client.GetFromJsonAsync<TutorProfileDto>($"{url}/api/profile/tutor/");
        }

        public async Task<bool> UpdateTutorProfile(string firstName, string lastName, List<string> subjects)
        {
            SetAuthHeader();

            var payload = new TutorProfileUpdateDto
            {
                FirstName = firstName,
                LastName = lastName,
                Subjects = subjects
            };

            var response = await client.PostAsJsonAsync($"{url}/api/profile/tutor/", payload);
            return response.IsSuccessStatusCode;
        }

        // ============================
        // DTO CLASSES
        // ============================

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

            [JsonPropertyName("role")]
            public string Role { get; set; }
        }

        public class LoginResponseDto
        {
            [JsonPropertyName("refresh")]
            public string Refresh { get; set; }

            [JsonPropertyName("access")]
            public string Access { get; set; }
        }

        public class StudentProfileDto
        {
            [JsonPropertyName("first_name")]
            public string FirstName { get; set; }

            [JsonPropertyName("last_name")]
            public string LastName { get; set; }

            [JsonPropertyName("grade_level")]
            public string GradeLevel { get; set; }
        }

        public class StudentProfileUpdateDto
        {
            [JsonPropertyName("first_name")]
            public string FirstName { get; set; }

            [JsonPropertyName("last_name")]
            public string LastName { get; set; }

            [JsonPropertyName("grade_level")]
            public string GradeLevel { get; set; }
        }

        public class TutorProfileDto
        {
            [JsonPropertyName("first_name")]
            public string FirstName { get; set; }

            [JsonPropertyName("last_name")]
            public string LastName { get; set; }

            [JsonPropertyName("subjects")]
            public List<string> Subjects { get; set; }
        }

        public class TutorProfileUpdateDto
        {
            [JsonPropertyName("first_name")]
            public string FirstName { get; set; }

            [JsonPropertyName("last_name")]
            public string LastName { get; set; }

            [JsonPropertyName("subjects")]
            public List<string> Subjects { get; set; }
        }
    }
}
