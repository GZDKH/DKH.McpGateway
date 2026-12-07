## ADDED Requirements

### Requirement: Default stable .NET 11 toolchain
Ordinary gateway and test builds SHALL select SDK11.0.100, net11.0 and C#15 with recommended analyzers11, immutable CI images and exact tool versions without an opt-in flag.

#### Scenario: Normal developer and CI build
- **WHEN** the solution and complete test suites execute
- **THEN** all four projects use net11.0/C#15 and existing mandatory gates remain enabled

### Requirement: Preserve MCP access and protocol behavior
Runtime migration SHALL preserve tenant-scoped public access, default-admin authorization, canonical OAuth resource, PII masking, downstream contracts and HTTP/stdio/legacy routes. Collection syntax SHALL retain ordinal key equality.

#### Scenario: Full authentication and transport qualification
- **WHEN** unit and real HTTP integration suites run
- **THEN** existing allowed, denied/default-closed, tool, resource, prompt and retirement assertions pass without changing production configuration

### Requirement: Qualify secure container restore and runtime
Docker SHALL select the pinned SDK11/runtime11 profile and reuse the canonical temporary authenticated restore implementation without persisting credential configuration in layers. Existing architecture-specific protoc and ReadyToRun behavior SHALL remain intact.

#### Scenario: Build and inspect the image
- **WHEN** the image is built from the reviewed source
- **THEN** restore and publish pass and network-disabled read-only inspection confirms net11.0/.NET11.0.0 and no persisted source/credential configuration
