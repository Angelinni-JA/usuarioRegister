using Perfiles.front.Models;
using System.Net.Http.Json;
using Blazored.LocalStorage;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;

namespace Perfiles.front.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;
        private readonly AuthenticationStateProvider _authStateProvider;
        private const string TokenKey = "authToken";
        private const string RefreshTokenKey = "refreshToken";
        private const string UserKey = "currentUser";
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public AuthService(HttpClient httpClient, 
                         ILocalStorageService localStorage, 
                         AuthenticationStateProvider authStateProvider)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
            _authStateProvider = authStateProvider;
        }

        public async Task<(bool success, string message)> LoginAsync(string email, string password)
        {
            try
            {
                var loginDto = new { Email = email, Password = password };
                var response = await _httpClient.PostAsJsonAsync("api/Auth/login", loginDto);
                
                if (response.IsSuccessStatusCode)
                {
                    var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>(_jsonOptions);
                    if (authResponse != null && !string.IsNullOrEmpty(authResponse.Token))
                    {
                        await _localStorage.SetItemAsync(TokenKey, authResponse.Token);
                        
                        if (!string.IsNullOrEmpty(authResponse.RefreshToken))
                        {
                            await _localStorage.SetItemAsync(RefreshTokenKey, authResponse.RefreshToken);
                        }

                        // Set the default authorization header
                        _httpClient.DefaultRequestHeaders.Authorization = 
                            new AuthenticationHeaderValue("Bearer", authResponse.Token);

                        // Notify authentication state change
                        ((AuthStateProvider)_authStateProvider).NotifyUserAuthentication(authResponse.Token);
                        
                        return (true, authResponse.Message ?? "Inicio de sesión exitoso");
                    }
                }
                
                // Handle error response
                var errorContent = await response.Content.ReadAsStringAsync();
                var errorMessage = "Error al iniciar sesión";
                
                try
                {
                    var errorObj = JsonSerializer.Deserialize<Dictionary<string, string>>(errorContent, _jsonOptions);
                    errorMessage = errorObj?.GetValueOrDefault("message", errorMessage) ?? errorMessage;
                }
                catch
                {
                    errorMessage = errorContent.Length > 100 ? errorContent.Substring(0, 100) + "..." : errorContent;
                }
                
                return (false, errorMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en LoginAsync: {ex}");
                return (false, $"Error de conexión: {ex.Message}");
            }
        }

        public async Task<(bool success, string message)> RegisterAsync(string nombreUsuario, string email, string password, string nombreCompleto)
        {
            try
            {
                var registerDto = new 
                { 
                    NombreUsuario = nombreUsuario,
                    Email = email,
                    Password = password,
                    NombreCompleto = nombreCompleto
                };
                
                var response = await _httpClient.PostAsJsonAsync("api/Auth/register", registerDto, _jsonOptions);
                
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<AuthResponse>(_jsonOptions);
                    return (true, result?.Message ?? "Registro exitoso. Por favor inicia sesión.");
                }
                
                // Handle error response
                var errorContent = await response.Content.ReadAsStringAsync();
                var errorMessage = "Error al registrar el usuario";
                
                try
                {
                    var errorObj = JsonSerializer.Deserialize<Dictionary<string, string>>(errorContent, _jsonOptions);
                    errorMessage = errorObj?.GetValueOrDefault("message", errorMessage) ?? errorMessage;
                }
                catch
                {
                    errorMessage = errorContent.Length > 100 ? errorContent.Substring(0, 100) + "..." : errorContent;
                }
                
                return (false, errorMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en RegisterAsync: {ex}");
                return (false, $"Error de conexión: {ex.Message}");
            }
        }

        public async Task LogoutAsync()
        {
            try
            {
                // Clear tokens from storage
                await _localStorage.RemoveItemAsync(TokenKey);
                await _localStorage.RemoveItemAsync(RefreshTokenKey);
                await _localStorage.RemoveItemAsync(UserKey);
                
                // Clear auth header
                _httpClient.DefaultRequestHeaders.Authorization = null;
                
                // Notify auth state change
                ((AuthStateProvider)_authStateProvider).NotifyUserLogout();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en LogoutAsync: {ex}");
                // Even if there's an error, we should still try to log the user out
                _httpClient.DefaultRequestHeaders.Authorization = null;
                ((AuthStateProvider)_authStateProvider).NotifyUserLogout();
            }
        }

        public async Task<bool> IsAuthenticatedAsync()
        {
            try
            {
                var token = await _localStorage.GetItemAsync<string>(TokenKey);
                if (string.IsNullOrWhiteSpace(token))
                    return false;

                // Optionally, you could validate the token expiration here
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task InitializeAsync()
        {
            var usuario = await _localStorage.GetItemAsync<Usuario>(UserKey);
            if (usuario != null)
            {
                UsuarioActual = usuario;
            }
        }

        public async Task<string> GetTokenAsync()
        {
            return await _localStorage.GetItemAsync<string>(TokenKey) ?? string.Empty;
        }

        public async Task<bool> RefreshTokenAsync()
        {
            try
            {
                var refreshToken = await _localStorage.GetItemAsync<string>(RefreshTokenKey);
                if (string.IsNullOrEmpty(refreshToken))
                    return false;

                var response = await _httpClient.PostAsJsonAsync("api/Auth/refresh-token", 
                    new { RefreshToken = refreshToken }, _jsonOptions);

                if (response.IsSuccessStatusCode)
                {
                    var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>(_jsonOptions);
                    if (authResponse != null && !string.IsNullOrEmpty(authResponse.Token))
                    {
                        await _localStorage.SetItemAsync(TokenKey, authResponse.Token);
                        
                        if (!string.IsNullOrEmpty(authResponse.RefreshToken))
                        {
                            await _localStorage.SetItemAsync(RefreshTokenKey, authResponse.RefreshToken);
                        }

                        _httpClient.DefaultRequestHeaders.Authorization = 
                            new AuthenticationHeaderValue("Bearer", authResponse.Token);
                        
                        return true;
                    }
                }
                
                // If refresh fails, log the user out
                await LogoutAsync();
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error refreshing token: {ex}");
                await LogoutAsync();
                return false;
            }
        }
    }

    public class AuthResponse
    {
        public bool Success { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
        public string? Message { get; set; }
        public DateTime? Expiration { get; set; }
    }
}
