using dl.ui.Services.Interface;
using dl.ui.ViewModels;
using System.Text.Json;

namespace dl.ui.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AuthService> _logger;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public AuthService(HttpClient httpClient, ILogger<AuthService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<LoginResponseViewModel?> LoginAsync(LoginViewModel model)
        {
            _logger.LogInformation("Attempting login for user: {Email}", model.Email);

            var content = new StringContent(JsonSerializer.Serialize(model), System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("auth/login", content);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Login failed for {Email} with status: {StatusCode}", model.Email, response.StatusCode);
                return null;
            }

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<LoginResponseViewModel>(json, _jsonOptions);
        }
    }
}
