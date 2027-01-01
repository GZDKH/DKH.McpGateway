# McpGateway Error Handling

## Purpose

Define canonical error codes, extensible `en-US` error message localization, structured OAuth configuration diagnostics, and shared tool input parsing guarantees for `DKH.McpGateway`.

## ADDED Requirements

### Requirement: Canonical McpGateway Error Catalog and Localizer Registration
`DKH.McpGateway` SHALL expose canonical `MCP_GATEWAY_*` error codes, `mcp_gateway.*` message keys, an immutable `FrozenDictionary`-backed `en-US` message catalog, and typed `PlatformException` factories, and SHALL register `IPlatformErrorMessageLocalizer` in `ConfigureServices.AddApplication`.

#### Scenario: Every message key has an English template and no orphan entries exist
- **WHEN** `McpGatewayErrorMessageCatalog.DefaultEnglishTemplates` is inspected
- **THEN** every constant declared in `McpGatewayErrorMessageKeys` exists with a non-empty template
- **AND** the template count equals the exact number of declared keys with no orphan entries

#### Scenario: Application DI resolves the McpGateway error localizer
- **WHEN** `ConfigureServices.AddApplication` is registered into an `IServiceCollection`
- **THEN** resolving `IPlatformErrorMessageLocalizer` returns `McpGatewayErrorMessageCatalog.Localizer`
- **AND** `PlatformExceptionMapper` formats `McpGatewayErrors` with canonical `ErrorCode`, `MessageKey`, and `en-US` text

### Requirement: Structured Fail-Closed OAuth Configuration Validation
`McpOAuthAuthentication.AddMcpOAuthAuthentication` SHALL reject invalid `Mcp:PublicEndpoint` and Keycloak external authorization server configurations with typed `PlatformException` instances from `McpGatewayErrors` while preserving fail-closed validation and loopback development rules.

#### Scenario: Invalid public endpoint fails closed with canonical PlatformException
- **WHEN** `Mcp:PublicEndpoint` is malformed, contains userinfo/query/fragment, uses non-loopback HTTP, has a trailing slash, or does not end with `/mcp`
- **THEN** `AddMcpOAuthAuthentication` throws a `PlatformException` carrying the matching `MCP_GATEWAY_PUBLIC_ENDPOINT_*` error code and `mcp_gateway.oauth.public_endpoint_*` message key

#### Scenario: Invalid or incomplete Keycloak OAuth configuration fails closed with canonical PlatformException
- **WHEN** `Platform:Auth:Keycloak` omits `AuthServerUrl`/`Realm` or configures an invalid or non-loopback HTTP `ExternalAuthServerUrl`
- **THEN** `AddMcpOAuthAuthentication` throws a `PlatformException` carrying the matching `MCP_GATEWAY_KEYCLOAK_*` error code and `mcp_gateway.oauth.keycloak_*` message key

### Requirement: Shared Cached Tool Input Parsing
`McpToolInput` SHALL provide shared GUID, string, and case-/delimiter-insensitive enum parsing across unpinned `CounterpartyToolInput` and `EngagementToolInput` helpers without changing accepted values or validation messages.

#### Scenario: Shared enum parser matches exact, normalized, and prefixed enum tokens
- **WHEN** `McpToolInput.TryParseEnum<TEnum>` receives an exact enum name, a snake_case/hyphenated token, or a prefixed enum token
- **THEN** it resolves the matching `TEnum` value
- **AND** invalid or blank tokens return `false` with `default(TEnum)`
