## Why

[Gateway #40](https://gitlab.xnata.com/gzdkh/gateways/DKH.McpGateway/-/issues/40) implements one part of [Infrastructure #221](https://gitlab.xnata.com/gzdkh/infra/DKH.Infrastructure/-/issues/221). The gateway runs .NET 11 but still selects 28 earlier service SDKs. Thirteen producers have released new .NET 11-only packages.

## What Changes

Integrate the 13 verified releases into central package management. Preserve tool input and output, authorization, tenant isolation, endpoint selection and the other 15 pins. Do not change Platform packages, producer repositories or CI.

## Capabilities

### New Capabilities

- `mcp-contract-consumption`: verify release identity and gateway compatibility for the selected downstream SDKs.

## Discovery decision and impact

Decision: integrate. On `70fa57f55bd6bd156f35648a2d9727cffb50e0f6`, the API and Application projects already use the SDKs through `Directory.Packages.props`. See [discovery](existing-implementation.json), [the pin list](https://gitlab.xnata.com/gzdkh/gateways/DKH.McpGateway/-/issues/40) and the [existing search boundary](../preserve-search-presence-in-mcp/proposal.md). Search compatibility from !180 is retained. No open MR or active lease shared the consumer scope at intake. The assigned worktree is `net11-221-mcp-01a26b68/DKH.McpGateway`, branch `build/40-net11-contracts-01a26b68`. Only DKH.McpGateway changes. No producer release, database, RPC, event or authentication change is required.
