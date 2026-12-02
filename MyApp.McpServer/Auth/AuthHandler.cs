namespace MyApp.McpServer.Auth
{
    public class AuthHandler(AuthService authService) : DelegatingHandler
    {
        private static string? _token;
        private static DateTime _expires;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (_token is null || DateTime.Now >= _expires)
            {
                var authResponse = await authService.GetAuthServerAccessTokenAsync(cancellationToken);

                _token = authResponse.AccessToken;
                _expires = DateTime.Now.AddSeconds(authResponse.ExpiresIn);
            }

            request.Headers.Authorization = new("Bearer", _token);

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
