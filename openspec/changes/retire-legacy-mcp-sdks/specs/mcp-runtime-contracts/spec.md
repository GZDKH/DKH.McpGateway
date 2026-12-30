## ADDED Requirements

### Requirement: Bind released .NET 11 service contracts

The gateway SHALL load the verified .NET 11 service contracts without DKH .NET 10 runtime assets.

#### Scenario: Contracts share a dependency

- **WHEN** the MCP host resolves Cart and Commerce alongside ProductCatalog
- **THEN** the selected Catalog assembly satisfies both clients and their protobuf descriptors load

#### Scenario: An incompatible dependency appears

- **WHEN** a release identity differs from the verified package or a DKH runtime asset targets .NET 10
- **THEN** the gateway release check rejects the graph before rollout

### Requirement: Preserve MCP authorization

Existing MCP tools SHALL retain tenant and scope restrictions with the upgraded clients.

#### Scenario: Storefront credentials call an admin tool

- **WHEN** a storefront caller invokes an admin-only tool by name
- **THEN** the gateway denies the call

#### Scenario: A storefront can list tools

- **WHEN** an authorized storefront requests its tool list
- **THEN** only the public storefront tools are visible
