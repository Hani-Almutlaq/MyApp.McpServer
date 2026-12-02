# MyApp.McpServer
A Model Context Protocol (MCP) templet based on an ASP.NET Core web HTTP API. This repository can be used as a general **template** for .NET HTTP MCP servers and adapted for ABP projects. Add tools in `MyApp.McpServer/Tools`, using `DateTimeTools.cs` as a reference.

## Requirements
- .NET 10 SDK

## Run
Set the required configuration values, then run the project:
~~~powershell
dotnet restore
dotnet run --project MyApp.McpServer
~~~

## Configuration
Configure the MCP server, MCP client, resource server, auth server, and JWT settings in `appsettings.json`.

## Endpoints
- `/mcp` — MCP HTTP endpoint; requires authorization.
- `/health` — health check.

## Using with ABP
1. In your ABP app, go to `Administration` --> `Open ID` --> `Applications`.
2. Configure a new application and add the MCP server.
3. Go to `Administration` --> `AI Management` --> `MCP Servers`.
4. Configure a new MCP server and add MCP details (MCP's JWT is the API key)
5. Go to `Administration` --> `AI Management` --> `Workspaces`.
6. Add the new MCP to your workspace.
