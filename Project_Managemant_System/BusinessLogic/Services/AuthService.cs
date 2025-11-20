using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Threading.Tasks;
using BusinessLogic.Interfaces;
using Security.Auth.Models;

namespace BusinessLogic.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(string securityApiBaseUrl)
        {
            _httpClient = new HttpClient { BaseAddress = new Uri(securityApiBaseUrl) };
        }

        public async Task<string> LoginAsync(string username, string password)
        {
            var request = new LoginRequest { Username = username, Password = password };
            var response = await _httpClient.PostAsJsonAsync("api/Users/login", request);

            if (!response.IsSuccessStatusCode) return null;

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            return result?.Token;
        }

        public async Task<bool> AddUserAsync(string username, string password, string role, string adminToken)
        {
            var request = new RegisterRequest { Username = username, Password = password, Role = role };

            var message = new HttpRequestMessage(HttpMethod.Post, "api/Users/register")
            {
                Content = JsonContent.Create(request)
            };
            message.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

            var response = await _httpClient.SendAsync(message);
            return response.IsSuccessStatusCode;
        }

        public async Task<IEnumerable<UsersResponse>> GetUsersAsync(string adminToken)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "api/Users");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode) return Enumerable.Empty<UsersResponse>();

            var users = await response.Content.ReadFromJsonAsync<IEnumerable<UsersResponse>>();
            return users ?? Enumerable.Empty<UsersResponse>();
        }

        public async Task<bool> DeleteUserAsync(string username, string adminToken)
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, $"api/Users/{username}");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

            var response = await _httpClient.SendAsync(request);

            return response.IsSuccessStatusCode;
        }

        public string GetUserRole(string token)
        {
            if (string.IsNullOrEmpty(token))
                return null;

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            return jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
        }
    }
}