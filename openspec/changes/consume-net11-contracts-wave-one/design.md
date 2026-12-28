## Decision

Keep the existing versionless project references. Update the central versions listed in issue 40 only after matching the producer commit, public repository URL and both package and DLL SHA-256 digests against the verified release inventory. Compare the restored API graph with protected main. Check each restored project against the same inventory so a stale package cache cannot substitute a different binary.

## Compatibility and rollout

The gateway already uses .NET 11. Existing registrations and transport tests cover the consumer boundary. Preserve the distinction between unknown and zero-valued search data, API-key scope and storefront isolation. No service publication, Platform update, endpoint, database migration or generated compiler bundle is part of this change.

Hold integration on any package identity discrepancy, new unsupported transitive input or failed gateway test. Revert the central versions together to restore the previous graph if rollout fails.
