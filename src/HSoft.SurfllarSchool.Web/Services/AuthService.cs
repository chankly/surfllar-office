using HSoft.SurfllarSchool.Web.Models.Auth;
using System.Net;
using System.Net.Http.Json;

namespace HSoft.SurfllarSchool.Web.Services
{
    public sealed class AuthService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly TokenStore _tokenStore;
        private readonly MonitorAuthenticationStateProvider _authenticationStateProvider;
        private readonly SemaphoreSlim _refreshLock = new(1, 1);

        public AuthService(
            IHttpClientFactory httpClientFactory,
            TokenStore tokenStore,
            MonitorAuthenticationStateProvider authenticationStateProvider)
        {
            _httpClientFactory = httpClientFactory;
            _tokenStore = tokenStore;
            _authenticationStateProvider = authenticationStateProvider;
        }

        public async Task LoginAsync(string email, string password, CancellationToken cancellationToken = default)
        {
            var client = _httpClientFactory.CreateClient("Auth");
            using var response = await client.PostAsJsonAsync(
                "identity/login",
                new LoginRequest(email, password),
                cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
                throw new ApiException(401, "Email o contraseña incorrectos.");

            if (!response.IsSuccessStatusCode)
                throw new ApiException((int)response.StatusCode, "No se pudo iniciar sesión.");

            var tokens = await response.Content.ReadFromJsonAsync<LoginResponse>(cancellationToken);
            if (tokens is null)
                throw new ApiException(500, "Respuesta de inicio de sesión inválida.");

            await _tokenStore.SetSessionAsync(tokens.AccessToken, tokens.RefreshToken, email);
            await _authenticationStateProvider.SetAuthenticatedAsync(email);
        }

        public async Task<bool> TryRefreshAsync(CancellationToken cancellationToken = default)
        {
            await _refreshLock.WaitAsync(cancellationToken);
            try
            {
                var refreshToken = await _tokenStore.GetRefreshTokenAsync();
                if (string.IsNullOrWhiteSpace(refreshToken))
                    return false;

                var client = _httpClientFactory.CreateClient("Auth");
                using var response = await client.PostAsJsonAsync(
                    "identity/refresh",
                    new RefreshRequest(refreshToken),
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    await ClearSessionAsync();
                    return false;
                }

                var tokens = await response.Content.ReadFromJsonAsync<LoginResponse>(cancellationToken);
                if (tokens is null)
                {
                    await ClearSessionAsync();
                    return false;
                }

                var email = await _tokenStore.GetEmailAsync() ?? string.Empty;
                await _tokenStore.SetSessionAsync(tokens.AccessToken, tokens.RefreshToken, email);
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                _refreshLock.Release();
            }
        }

        public async Task LogoutAsync()
        {
            await ClearSessionAsync();
        }

        private async Task ClearSessionAsync()
        {
            await _tokenStore.ClearAsync();
            await _authenticationStateProvider.SetAnonymousAsync();
        }
    }
}
