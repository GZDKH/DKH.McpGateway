## Consumer boundary

Preserve the existing API and Application projects. Keep the payment and first-wave pins intact. Cart references Commerce 2.0.0. Use that released transitively selected version without introducing a new gateway client or enabling solution-wide transitive pinning.

## Risks and verification

A successful restore can hide broken assembly references. Verify registry provenance and bytes, then inspect each project graph. Load each client through the built API dependency and runtime configuration, resolve referenced types and evaluate protobuf file descriptors. Check that references to ProductCatalog 7.0.0.0 resolve to 7.1.0.0. Exercise HTTP and unit tests including denial, tenant scoping and data presence cases.

## Rollout

Block integration on missing releases, .NET 10 assets, unresolved types or changed access behavior. Verify the deployed image revision, readiness and physical SDKs after the protected push. If rollout fails, retain the previous image for authorized recovery and revert the central versions together.
