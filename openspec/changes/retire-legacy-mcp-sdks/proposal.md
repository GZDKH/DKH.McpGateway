## Why

[Gateway #42](https://gitlab.xnata.com/gzdkh/gateways/DKH.McpGateway/-/issues/42) continues [Infrastructure #221](https://gitlab.xnata.com/gzdkh/infra/DKH.Infrastructure/-/issues/221). At `5ac0be6e7b9a3bdfae95f38643ba20d61c09cab8` the .NET 11 API still loads 14 DKH .NET 10 assets. The [first wave](../consume-net11-contracts-wave-one/proposal.md) covered a different set of SDKs.

## What Changes

Decision: integrate. Update 13 direct legacy versions and the dual-target Assistant package in `Directory.Packages.props`. Cart 2 brings the remaining legacy edge, Commerce, to .NET 11 transitively. Preserve Payment 0.37.0, which already ships only .NET 11. See the [release identities](../../../docs/evidence/mcp-net11-contracts-42.json).

## Capabilities

### New Capabilities

- `mcp-runtime-contracts` verifies the full downstream SDK graph loaded by the MCP host.

## Impact and discovery

Only DKH.McpGateway changes. The existing references in `DKH.McpGateway.Application/DKH.McpGateway.Application.csproj` and registrations in `GrpcEndpointsRegistration.cs` cover these clients. Keep both ProductManagement clients and existing authorization, storefront scope and RPC routing. No new endpoints, data model, events, producer changes, package publishing or CI changes.

The leased worktree `exit10-01a2b9eb` owns `build/42-net11-clients-01a2b9eb`. The Platform bot in !247 owns separate versions. This update leaves #31 and #6 to their owners.
