# Proposal: Unify McpGateway Error Handling, Localizer DI, and Tool Input Parsing

## Why

`DKH.McpGateway` is already upgraded to `DKH.Platform@2.2.0` and `DKH.Platform.Core@2.3.0`, yet it lacks a canonical error code catalog and `IPlatformErrorMessageLocalizer` registration:

- `DKH.McpGateway.Api/McpOAuthAuthentication.cs` throws six raw `InvalidOperationException` instances for invalid `Mcp:PublicEndpoint` and Keycloak OAuth metadata configurations without canonical error codes or localizable message keys.
- `CounterpartyToolInput.cs` and `EngagementToolInput.cs` duplicate GUID/string/enum parsing helpers (`ToGuid`, `ToGuidOrNull`, `OptionalString`, `TryParseEnum`, `ParseOptionalEnum`, `NormalizeEnumToken`), and `TryParseEnum` allocates `Enum.GetNames<TEnum>()` plus a `StringBuilder` per enum member on every fallback lookup.

## Gate 1 — Existing-Implementation Evidence

- **Repository:** `DKH.McpGateway` at `origin/main` (`c45a13facc4a5830de525bc78965c31d74ee494e`).
- **Deterministic discovery (`discover-existing.py`):**
  - `McpGatewayErrorCodes`, `IPlatformErrorMessageLocalizer`, `PlatformException`: 0 matches.
  - Raw `InvalidOperationException` throws in unpinned API code: `DKH.McpGateway.Api/McpOAuthAuthentication.cs` (lines 62, 69, 76, 105, 116, 123).
  - Pinned files in `docs/security-reviews/2026-10-26-inventory-exact-tools.json` and `docs/security-reviews/search-presence-receiving-28.json` (`Tools/Inventory/*`, `Tools/Products/*`, `Tools/StorefrontPublic/*`, `Tools/Common/ProductSearchProjection.cs`, `Tools/Common/ScopedProductSearch.cs`, `GrpcEndpointsRegistration.cs`, `.csproj`, `Directory.Packages.props`) are explicitly out of scope and untouched.
- **Tracker & branches:** Issue `gzdkh/gateways/DKH.McpGateway#48`, 0 overlapping MRs/worktrees.
- **Decision:** `new` — introduce canonical `DKH.McpGateway` error catalog, localizer DI registration, unpinned OAuth config exception migration, and shared cached/stack-allocated `McpToolInput`.

## What Changes

1. Add `McpGatewayErrorCodes`, `McpGatewayErrorMessageKeys`, `FrozenDictionary`-backed `en-US` `McpGatewayErrorMessageCatalog`, and `McpGatewayErrors` in `DKH.McpGateway.Application/Errors/`.
2. Register `IPlatformErrorMessageLocalizer` in `DKH.McpGateway.Application/ConfigureServices.cs` (`AddApplication`) without modifying `Program.cs` or `.csproj` files.
3. Migrate all 6 raw `InvalidOperationException` configuration validation throws in `McpOAuthAuthentication.cs` onto `McpGatewayErrors` while preserving all allowed and denied/default-closed OAuth behaviors.
4. Extract shared `DKH.McpGateway.Application/Tools/Common/McpToolInput.cs` with per-enum `FrozenDictionary` caching and `stackalloc` token normalization, and delegate `CounterpartyToolInput` and `EngagementToolInput` to it.
5. Add unit tests for catalog completeness, factory metadata, `IPlatformErrorMessageLocalizer` DI resolution, `PlatformExceptionMapper`, OAuth allowed/denied cases, and `McpToolInput`.

## Non-Goals

- Modifying `Program.cs`, `.csproj` files, `Directory.Packages.props`, or any file pinned in `docs/security-reviews/*.json`.
- Changing OAuth resource audience semantics, KnownProxies validation, API-key middleware admission rules, or storefront public tool gates.
- Adding non-`en-US` translation packs in this slice.

## Affected Repositories

- `gzdkh/gateways/DKH.McpGateway` (issue `#48`)
