## Why

DKH.McpGateway #49, R26.B. BroadcastService !210 introduced a durable delivery attempt to distinguish an unresolved send from an unclaimed pending row. This consumer still uses 2.0.0 and drops that information.

## What Changes

- Upgrade the existing package reference to 2.1.0 and map optional field 20 on authorized reads.
- Preserve historical responses with no attempt and keep existing permissions and operations.

## Capabilities

### New Capabilities

- broadcast-attempt-projection preserves the producer identifier in the existing response.

## Impact

Existing admin MCP broadcast tool responses. No additional RPC, report operation, database changes or new settings.
