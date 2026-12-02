using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Json;

namespace MyApp.McpServer.Auth
{
    public class AuthService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;
        private readonly HttpClient _httpClient;

        public AuthService(IConfiguration configuration, ILogger<AuthService> logger, HttpClient httpClient)
        {
            _configuration = configuration;
            _logger = logger;
            _httpClient = httpClient;
        }

        public AccessTokenResponse GetMcpServerAccessToken()
        {
            _logger.LogInformation("Generating MCP access token.");

            var jwtKey = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT key missing.");
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer missing."),
                audience: _configuration["Jwt:Audience"] ?? throw new InvalidOperationException("Jwt:Audience missing."),
                signingCredentials: credentials
            );

            return new AccessTokenResponse
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresIn = (long)TimeSpan.FromDays(365).TotalSeconds,
                RefreshToken = string.Empty
            };
        }

        public async Task<AccessTokenResponse> GetAuthServerAccessTokenAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Getting access token from auth server...");

            // Preper the request content to request access token
            var clientId = _configuration["AuthServer:ClientId"] ?? throw new InvalidOperationException("ClientId is missing.");
            var clientSecret = _configuration["AuthServer:ClientSecret"] ?? throw new InvalidOperationException("ClientSecret is missing.");
            using var requestContent = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = clientId,
                ["client_secret"] = clientSecret,
                ["grant_type"] = "client_credentials",
                ["scope"] = "QueuingSystemApp"
            });

            // Send the request to the auth server
            using var response = await _httpClient.PostAsync("connect/token", requestContent, cancellationToken);
            response.EnsureSuccessStatusCode();

            // Parse the response to extract the access token and its expiration time
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            var token = doc.RootElement.GetProperty("access_token").GetString();
            var expires = DateTime.Now.AddSeconds(doc.RootElement.GetProperty("expires_in").GetInt32() - 60);

            // Validate the extracted token and expiration time
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("Access token missing in response.");
            if (expires <= DateTime.Now)
                throw new InvalidOperationException("Access token is already expired.");

            // Return the access token and its expiration time
            return new AccessTokenResponse
            {
                AccessToken = token,
                ExpiresIn = (long)(expires - DateTime.Now).TotalSeconds,
                RefreshToken = string.Empty
            };
        }
    }
}
