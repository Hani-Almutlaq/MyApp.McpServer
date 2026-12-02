using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using ModelContextProtocol.AspNetCore.Authentication;
using MyApp.McpServer.Auth;
using System.Net;
using System.Text;

#region Builder Configurations
var builder = WebApplication.CreateBuilder(args);

var mcpServer = builder.Configuration["McpServer:BaseUrl"]
    ?? throw new InvalidOperationException("MCP server URL is not configured.");
var mcpClient = builder.Configuration["McpClient:BaseUrl"]
    ?? throw new InvalidOperationException("MCP client URL is not configured.");
var resourceServer = builder.Configuration["ResourceServer:BaseUrl"]
    ?? throw new InvalidOperationException("Resource server URL is not configured.");
var authServer = builder.Configuration["AuthServer:BaseUrl"]
    ?? throw new InvalidOperationException("Auth server URL is not configured.");

// Configure external logging file
builder.Services.AddLogging(config =>
{
    config.AddConsole();
    config.AddDebug();
    config.AddFile("Logs/{Date}.txt");
});

// Configure HTTP logging
builder.Services.AddHttpLogging();

// Configure CORS policy for MCP browser client
builder.Services.AddCors(options =>
{
    options.AddPolicy("McpBrowserClient", policy =>
    {
        policy.WithOrigins(mcpClient)
            .WithMethods("GET")
            .WithHeaders(HeaderNames.ContentType, HeaderNames.Authorization, "MCP-Protocol-Version")
            .WithExposedHeaders(HeaderNames.WWWAuthenticate);
    });
});

// Configure authentication for MCP server using JWT Bearer
builder.Services.AddAuthentication(options =>
{
    options.DefaultChallengeScheme = McpAuthenticationDefaults.AuthenticationScheme;
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = false,
        ValidAudience = mcpClient,
        ValidIssuer = mcpServer,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
    if (builder.Environment.IsDevelopment())
    {
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($"JWT failed: {context.Exception.Message}");
                return Task.CompletedTask;
            }
        };
    }
})
.AddMcp(options =>
{
    options.ResourceMetadata = new()
    {
        Resource = resourceServer,
        AuthorizationServers = [authServer],
        ScopesSupported = ["MyAppScope"]
    };
});

// Configure authorization for MCP server
builder.Services.AddAuthorization();

// Configure base URL for this mcp server
builder.WebHost.UseUrls(mcpServer);

// Configure MCP server with HTTP transport and expose tools from assembly
builder.Services.AddMcpServer()
    .WithHttpTransport(options => options.Stateless = true)
    .AddAuthorizationFilters()
    .WithToolsFromAssembly();

// Configure health checks
builder.Services.AddHealthChecks();

// Configure response compression
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});
#endregion

#region DI Registrations
builder.Services.AddTransient<AuthHandler>();

builder.Services.AddHttpClient<AuthService>(client =>
{
    client.BaseAddress = new Uri(authServer);
    client.DefaultRequestVersion = HttpVersion.Version20;
    client.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrHigher;
});

builder.Services.AddHttpClient("tool", client =>
{
    client.BaseAddress = new Uri(resourceServer);
    client.DefaultRequestVersion = HttpVersion.Version20;
    client.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrHigher;
}).AddHttpMessageHandler<AuthHandler>();
#endregion

#region Middleware Configurations
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    var mcpToken = app.Services.GetRequiredService<AuthService>().GetMcpServerAccessToken();
    Console.WriteLine($"Generated MCP Token: {mcpToken.AccessToken}");

    var authToken = await app.Services.GetRequiredService<AuthService>().GetAuthServerAccessTokenAsync();
    Console.WriteLine($"Auth Server Token: {authToken.AccessToken}");
}

app.UseHttpsRedirection();
app.UseResponseCompression();
app.UseHttpLogging();
app.UseCors("McpBrowserClient");
app.UseAuthentication();
app.UseAuthorization();
app.MapHealthChecks("/health");
app.MapMcp("/mcp").RequireAuthorization().RequireCors("McpBrowserClient");
app.Run();
#endregion
