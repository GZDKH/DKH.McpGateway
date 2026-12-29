## Context
One native target belongs to the solution. The two checks use the same repository layout.

## Goals / Non-Goals
Reduce redundant compilation and verify changed C# inputs. Use the existing prepared SDK 11.0.101 with local verification of SQLite files. Keep real native tests, migration checks and TRX verification.

## Decisions
Use the shared same-pipeline transfer with conservative fallback. Verify the existing class-level selector against `tests/DKH.McpGateway.IntegrationTests/Auth/McpHttpSurfaceAuthorizationTests.cs`.

Link the same `tests/Support/GrpcTestHelpers.cs` from both test projects. Keeping a helper inside a sibling suite makes the compiler inputs ambiguous to the selector. Keep its content, namespace and logical link name unchanged. A shared fixture edit retains both suites.

## Risks / Trade-offs
The native job waits for the build. Compare total runner usage and wall time separately. Uncertain inputs retain full coverage.

No package, event, migration, API or downstream consumer changes are required.

## Migration Plan
Check CI Lint, verify native reports and compare job durations. Revert the CI changes together to roll back.
