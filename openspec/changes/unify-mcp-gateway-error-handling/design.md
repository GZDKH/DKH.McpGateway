# Design: Unify McpGateway Error Handling, Localizer DI, and Tool Input Parsing

## Context

`DKH.McpGateway` is a stateless MCP transport and tool adapter running on `DKH.Platform@2.2.0` and `DKH.Platform.Core@2.3.0`. Because `DKH.McpGateway.Application` already references `DKH.Platform`, canonical error definitions, `en-US` message templates, and `IPlatformErrorMessageLocalizer` registration can live in `DKH.McpGateway.Application` without modifying `Program.cs` or any `.csproj` manifest.

## Decisions

### 1. Canonical Application Error Catalog (`DKH.McpGateway.Application/Errors/`)
- `McpGatewayErrorCodes`: canonical `UPPER_SNAKE_CASE` constants prefixed with `MCP_GATEWAY_`.
- `McpGatewayErrorMessageKeys`: canonical dot-delimited localization keys prefixed with `mcp_gateway.`.
- `McpGatewayErrorMessageCatalog`: `FrozenDictionary<string, string>` (`StringComparer.Ordinal`) containing the complete `en-US` template map and shared `DefaultPlatformErrorMessageLocalizer` instance (`Localizer`).
- `McpGatewayErrors`: typed factory methods creating `PlatformException` instances with exact `ErrorCode`, `MessageKey`, `HttpStatusCode.InternalServerError`, named `MessageArgs`, and formatted fallback messages matching prior configuration validation diagnostics.

### 2. Localizer Registration in `ConfigureServices.AddApplication`
- Register `services.AddSingleton<IPlatformErrorMessageLocalizer>(McpGatewayErrorMessageCatalog.Localizer);` inside `DKH.McpGateway.Application/ConfigureServices.cs`.
- `Program.cs` already calls `builder.Services.AddApplication()`, so the localizer is automatically available across HTTP and stdio hosts without modifying `Program.cs`.

### 3. Unpinned OAuth Configuration Exception Migration
- Migrate all 6 configuration validation throws in `DKH.McpGateway.Api/McpOAuthAuthentication.cs` onto `McpGatewayErrors` and deduplicate the HTTP(S) absolute URI check.
- Preserve every fail-closed check (absolute HTTP/HTTPS URL, no userinfo/query/fragment, exact `/mcp` path without trailing slash, HTTPS required outside loopback, required Keycloak `AuthServerUrl` and `Realm`) and all allowed/denied OAuth tests in `McpOAuthAuthenticationTests.cs`.

### 4. Shared `McpToolInput` Deduplication and Enum Lookup Caching
- Create `DKH.McpGateway.Application/Tools/Common/McpToolInput.cs` consolidating `ToGuid`, `ToGuidOrNull`, `OptionalString`, `Required`, `TryParseEnum<TEnum>`, `ParseOptionalEnum<TEnum>`, and `ParseRequiredEnum<TEnum>` used by `CounterpartyToolInput` and `EngagementToolInput`.
- Cache normalized enum names once per `TEnum` using `FrozenDictionary<string, TEnum>` with `GetAlternateLookup<ReadOnlySpan<char>>()` plus a pre-normalized suffix array, normalizing input tokens on the stack (`stackalloc char[128]`) to eliminate per-call `Enum.GetNames<TEnum>()` and `StringBuilder` allocations.

## Cross-Repository & Compatibility Impact

- **Contracts / Events / Migrations:** None.
- **Consumers:** Backward-compatible; MCP tool schemas, authorization boundaries, OAuth metadata, and error text remain preserved while startup configuration failures emit structured `PlatformException` codes and localization keys.
