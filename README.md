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

Install SDK **11.0.101**. `global.json` disables SDK roll-forward and prerelease
selection. Builds target **.NET 11 and C# 15**, with the recommended .NET 11
analyzers. Shared CI and Docker use immutable .NET 11 image references, and CI
pins the EF CLI to 11.0.1. The HTTP integration suite uses TestHost 11. Platform
and downstream contract package versions continue to follow their producer CI.

```bash
dotnet restore DKH.McpGateway.slnx
dotnet build DKH.McpGateway.slnx -c Release --no-restore
dotnet format DKH.McpGateway.slnx --verify-no-changes --no-restore
dotnet test DKH.McpGateway.slnx -c Release --no-build
```

Docker reuses Infrastructure's temporary authenticated restore helper, with
BuildKit secrets on both restore stages. The final image uses .NET and ASP.NET
11.0.1. The upgrade preserves MCP authorization, tenant isolation, the OAuth
resource, routes and downstream configuration.

## Merge request checks

The shared [.NET profile](https://gitlab.xnata.com/gzdkh/infra/DKH.Infrastructure/-/blob/ffca73b6fe45f387b2bf96de9390ef06959732d9/docs/en/infrastructure/dotnet-test-impact.md) checks changed C# files on narrow MRs.
The native job verifies the same pipeline's Release output before testing.
An unusable handoff falls back to compilation. Shared build inputs retain
full coverage. Confirm actual execution in the integration report.

Link the same `tests/Support/GrpcTestHelpers.cs` from both test projects. Keeping a helper inside a sibling suite makes the compiler inputs ambiguous to the selector. Keep its content, namespace and logical link name unchanged. A shared fixture edit retains both suites.

### CI-only main pushes

When only the root CI configuration and approved evidence change, the
shared guard checks the diff and omits release jobs. Application changes
retain the usual release process.

On merge requests, the shared CI v2 gateway profile verifies the Release build
before reuse and checks the Docker network on the selected build runner.

### Docker packaging

Local image builds require registry read access to the digest-pinned
Infrastructure package helper image. The runtime copies dependencies first
and application files last. The base stage stays first for Visual Studio fast mode.
