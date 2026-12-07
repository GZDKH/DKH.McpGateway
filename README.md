# DKH.McpGateway

MCP (Model Context Protocol) gateway that exposes DKH ecosystem functionality to AI clients such as Claude Desktop, Claude Code, and Cursor.

## Documentation

- [Architecture Docs (EN)](https://github.com/GZDKH/DKH.Architecture/blob/main/en/services/gateway/mcp-gateway-index.md)
- [Architecture Docs (RU)](https://github.com/GZDKH/DKH.Architecture/blob/main/ru/services/gateway/mcp-gateway-index.md)
- [Local Docs](./docs/README.md)

## Quick Start

```bash
dotnet restore DKH.McpGateway.slnx
dotnet build DKH.McpGateway.slnx -c Release
dotnet run --project DKH.McpGateway.Api
```

## Build toolchain

Install SDK **11.0.100**. `global.json` disables SDK roll-forward and prerelease
selection. Builds target **.NET 11 and C# 15**, with the recommended .NET 11
analyzers. Shared CI and Docker use immutable .NET 11 image references, and CI
pins the EF CLI to 11.0.0. The HTTP integration suite uses TestHost 11. Platform
and downstream contract package versions continue to follow their producer CI.

```bash
dotnet restore DKH.McpGateway.slnx
dotnet build DKH.McpGateway.slnx -c Release --no-restore
dotnet format DKH.McpGateway.slnx --verify-no-changes --no-restore
dotnet test DKH.McpGateway.slnx -c Release --no-build
```

Docker reuses Infrastructure's temporary authenticated restore helper, with
BuildKit secrets on both restore stages. The final image uses .NET and ASP.NET
11.0.0. The upgrade preserves MCP authorization, tenant isolation, the OAuth
resource, routes and downstream configuration.
