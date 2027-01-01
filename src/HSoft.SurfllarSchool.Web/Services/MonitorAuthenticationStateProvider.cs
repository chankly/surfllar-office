using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace HSoft.SurfllarSchool.Web.Services
{
    public sealed class MonitorAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly TokenStore _tokenStore;
        private ClaimsPrincipal _current = new(new ClaimsIdentity());
        private bool _loaded;

        public MonitorAuthenticationStateProvider(TokenStore tokenStore)
        {
            _tokenStore = tokenStore;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            if (!_loaded)
                await LoadAsync();

            return new AuthenticationState(_current);
        }

        public Task SetAuthenticatedAsync(string email)
        {
            _current = CreatePrincipal(email);
            _loaded = true;
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_current)));
            return Task.CompletedTask;
        }

        public Task SetAnonymousAsync()
        {
            _current = new ClaimsPrincipal(new ClaimsIdentity());
            _loaded = true;
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_current)));
            return Task.CompletedTask;
        }

        private async Task LoadAsync()
        {
            var accessToken = await _tokenStore.GetAccessTokenAsync();
            var email = await _tokenStore.GetEmailAsync();

            _current = string.IsNullOrWhiteSpace(accessToken)
                ? new ClaimsPrincipal(new ClaimsIdentity())
                : CreatePrincipal(email ?? string.Empty);
            _loaded = true;
        }

        private static ClaimsPrincipal CreatePrincipal(string email) =>
            new(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.Name, email),
                new Claim(ClaimTypes.Email, email)
            ], "IdentityBearer"));
    }
}
