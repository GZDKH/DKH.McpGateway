## Decisions
Use the shared CI-only include after the service templates. The root CI
file must change. Only named review and OpenSpec evidence and README may
accompany it. The verification job checks both revisions. A failed diff
fails the check. Other changes retain the original release paths.

## Cross-repository impact
No changes to application contracts, packages, events, migrations,
downstream consumers, or production settings.

## Rollback
Revert the entrypoint and its evidence together to restore the previous graph.

## Check scheduling
Keep project-specific OpenSpec routing in the shared validator. Where no
fast override applies, use the Docker pool for evidence and archive checks.
The scripts, images and failure policies stay unchanged.

## Merge request scheduling
Use the shared compact-native profile for merge requests only. The build
retains formatting and any unit tests. The single integration worker checks the
Release archive and the selected runner's Docker and network prerequisites.
Both build runners can take the job. Configuration runs on the Docker pool.
