using Microsoft.JSInterop;

namespace HSoft.SurfllarSchool.Web.Services
{
    public sealed class TokenStore
    {
        private const string AccessTokenKey = "surfllar.accessToken";
        private const string RefreshTokenKey = "surfllar.refreshToken";
        private const string EmailKey = "surfllar.email";

        private readonly IJSRuntime _jsRuntime;

        public TokenStore(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public Task<string?> GetAccessTokenAsync() => GetAsync(AccessTokenKey);

        public Task<string?> GetRefreshTokenAsync() => GetAsync(RefreshTokenKey);

        public Task<string?> GetEmailAsync() => GetAsync(EmailKey);

        public async Task SetSessionAsync(string accessToken, string refreshToken, string email)
        {
            await _jsRuntime.InvokeVoidAsync("surfllar.setItem", AccessTokenKey, accessToken);
            await _jsRuntime.InvokeVoidAsync("surfllar.setItem", RefreshTokenKey, refreshToken);
            await _jsRuntime.InvokeVoidAsync("surfllar.setItem", EmailKey, email);
        }

        public async Task ClearAsync()
        {
            await _jsRuntime.InvokeVoidAsync("surfllar.removeItem", AccessTokenKey);
            await _jsRuntime.InvokeVoidAsync("surfllar.removeItem", RefreshTokenKey);
            await _jsRuntime.InvokeVoidAsync("surfllar.removeItem", EmailKey);
        }

        private async Task<string?> GetAsync(string key) =>
            await _jsRuntime.InvokeAsync<string?>("surfllar.getItem", key);
    }
}
