using System.Net;
using System.Net.Http.Headers;

namespace HSoft.SurfllarSchool.Web.Services
{
    public sealed class AuthTokenHandler : DelegatingHandler
    {
        private readonly TokenStore _tokenStore;
        private readonly AuthService _authService;

        public AuthTokenHandler(TokenStore tokenStore, AuthService authService)
        {
            _tokenStore = tokenStore;
            _authService = authService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await _tokenStore.GetAccessTokenAsync();
            var hadToken = !string.IsNullOrWhiteSpace(token);

            if (hadToken && request.Headers.Authorization is null)
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await base.SendAsync(request, cancellationToken);

            if (response.StatusCode != HttpStatusCode.Unauthorized || !hadToken)
                return response;

            var refreshed = await _authService.TryRefreshAsync(cancellationToken);
            if (!refreshed)
                return response;

            response.Dispose();
            var newToken = await _tokenStore.GetAccessTokenAsync();
            using var retry = await CloneRequestAsync(request, cancellationToken);
            retry.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newToken);

            return await base.SendAsync(retry, cancellationToken);
        }

        private static async Task<HttpRequestMessage> CloneRequestAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var clone = new HttpRequestMessage(request.Method, request.RequestUri);

            if (request.Content is not null)
            {
                var bytes = await request.Content.ReadAsByteArrayAsync(cancellationToken);
                var content = new ByteArrayContent(bytes);
                foreach (var header in request.Content.Headers)
                    content.Headers.TryAddWithoutValidation(header.Key, header.Value);
                clone.Content = content;
            }

            foreach (var header in request.Headers)
            {
                if (!string.Equals(header.Key, "Authorization", StringComparison.OrdinalIgnoreCase))
                    clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            return clone;
        }
    }
}
