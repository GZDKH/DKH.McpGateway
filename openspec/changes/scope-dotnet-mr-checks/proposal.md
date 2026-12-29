## Why
DKH.McpGateway currently builds Release again in its native test job. Narrow changes can also run unrelated formatting and test checks.

## Discovery
Decision: integrate. In `gzdkh/gateways/DKH.McpGateway` at `cca737741da7fdd7924fd4019e6555a087fbfe16`, `.gitlab-ci.yml` includes the standard .NET service profile. The integration project links `tests/DKH.McpGateway.Tests/Infrastructure/GrpcTestHelpers.cs` from its sibling project. The selector treats that layout as dynamic compilation and requests the full suite.

The shared [Release profile](https://gitlab.xnata.com/gzdkh/infra/DKH.Infrastructure/-/blob/47b484b0189357cd979505e7e35698f4bacdff4a/ci-cd/gitlab/dotnet-service-reuse.gitlab-ci.yml) already provides the handoff. Its selector accepts an unchanged fixture in `tests/Support`. Only DKH.McpGateway changes. No new template, runtime protocol, authorization or publication change is in scope.

Tracking: [#41](https://gitlab.xnata.com/gzdkh/gateways/DKH.McpGateway/-/issues/41) under Infrastructure #213. Branch `perf/41-impact-01a2adf1` in `gateways/DKH.McpGateway/.worktrees/perf-41-impact-01a2adf1`.

## What Changes
Adopt the verified shared MR profile from Infrastructure !1059, !1060 and !1062. Keep local publication and deployment gates and the existing OpenSpec versions.

Move the shared helper into tests/Support and link it from both existing test projects.

## Capabilities
### New Capabilities
- `service-ci` for scoped MR verification.

## Impact
Test selection and CI only. No runtime, package or data change.
