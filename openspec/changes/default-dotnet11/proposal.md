## Why

Infrastructure#173 requires maintained .NET projects to default to .NET11/C#15. McpGateway maine056507b1a025a914c264dd9276ac4fa86cdac44 still floats SDK/CI/container selection and targets net10/C#14.

## What Changes

Pin SDK11.0.100 without roll-forward/prereleases, net11.0/C#15/analyzers11, immutable shared CI and SDK/runtime image profiles, exact EF tooling and TestHost11 for the existing HTTP integration suite. Reuse Infrastructure's temporary authenticated restore helper in both Docker restore stages. Retain the exact ordinal comparer through C#15 collection arguments in the HTTP fixture key map. Use .NET11 JsonElement.Parse in the 67 test parse sites flagged by CA2026, removing undisposed JsonDocument owners while preserving existing JSON arguments and assertions; remove one compiler-detected unused using.

## Capabilities

### New Capabilities
- `dotnet-toolchain`: deterministic gateway/test toolchain and qualified container runtime.

### Modified Capabilities
None.

## Discovery decision and impact

Integrate existing owners; see [scoped discovery](existing-implementation.json). All CI-owned Platform and producer contract versions, MCP libraries, public tools/resources/prompts and production configuration remain unchanged. The gateway has no database or produced contract package. Preserve every CI native-admission rule; the existing IntegrationTests project is selected before historical finite omission. No new authentication, tenant, OAuth, PII, downstream-domain or transport behavior is introduced. Full tests/format, Docker/runtime proof, independent review/full source qualification/MR/main/deployment/runtime and owned cleanup remain required.
