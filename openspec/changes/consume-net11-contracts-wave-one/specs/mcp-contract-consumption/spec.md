## ADDED Requirements

### Requirement: Consume verified .NET 11 SDK releases

The gateway SHALL use only the thirteen releases selected in issue 40 for this update. Each SHALL resolve to the verified net11.0 assembly and its recorded package identity. Other direct SDK and Platform versions SHALL remain unchanged.

#### Scenario: A release is available

- **WHEN** restoring the gateway and test projects
- **THEN** each selected SDK resolves at its approved version, producer revision and archive and assembly SHA-256 digests
- **AND** the remaining service SDKs keep their previous versions

#### Scenario: An archive differs from the producer release

- **WHEN** a selected package or assembly differs from the recorded digest
- **THEN** the release check fails and integration remains blocked

### Requirement: Preserve the gateway surface

Existing MCP calls SHALL retain authorization, tenant scope, downstream routing and response semantics after the SDK upgrade.

#### Scenario: Search data is absent

- **WHEN** a search response omits an optional financial value
- **THEN** the affected MCP tool preserves absence without inventing a zero value

#### Scenario: Access is denied

- **WHEN** a caller lacks the required MCP or storefront authorization
- **THEN** access remains denied by the existing gateway policy
