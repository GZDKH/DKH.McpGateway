## ADDED Requirements
### Requirement: Scoped DKH.McpGateway checks
The MR pipeline SHALL use the pinned shared format and test selector with verified same-pipeline Release output, keeping blocking native reports and existing release gates.

#### Scenario: Verified native output
- **WHEN** the native job accepts the current build
- **THEN** it runs selected tests without recompiling

#### Scenario: Unknown inputs
- **WHEN** build dependencies change
- **THEN** all tests remain required

#### Scenario: Current isolated class
- **WHEN** the existing isolated test file `McpHttpSurfaceAuthorizationTests.cs` changes without shared inputs
- **THEN** the selector identifies the affected integration class

#### Scenario: Shared test input
- **WHEN** the shared file `tests/Support/GrpcTestHelpers.cs` changes
- **THEN** both test projects remain required and compile the same single copy
