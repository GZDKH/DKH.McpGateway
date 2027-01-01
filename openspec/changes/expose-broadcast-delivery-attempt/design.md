## Context

At 64c2a843, Directory.Packages.props pins DKH.BroadcastService.Contracts 2.0.0. Tools/Broadcast/BroadcastMapper.cs already maps the provider message ID and retry count. The producer owns the journal at 4cb1c1f2. Published NuGet 2.1.0 includes the same v1 messages and GuidValue field 20.

## Goals / Non-Goals

Expose the current attempt to authorized callers without inferring it from other fields. Keep receipt submission and retry decisions in their existing owners.

## Decisions

Replace the shared anonymous projection with a typed BroadcastResponse and update the central package pin. Preserve each JSON name explicitly because McpJsonDefaults.Options uses the original member names. Only the new property omits null. Reuse the existing optional GuidValue representation. Omit absent IDs. Preserve original strings, operations, status and caller access. No localization, error policy or per-request lookups are needed for this value.

## Risks / Trade-offs

An ID observed now cannot identify a prior receipt. The identifier grants no authority. The MCP tool inventory intentionally excludes report_delivery_result.

## Migration Plan

The compatible producer and package have shipped. Verify both shapes and access tests. Roll back this consumer independently while the compatible producer remains in service. Universal mandatory IDs require separate evidence for reporting clients.

## Verification

Both the list and tagged read missed the identifier before switching the projection. All nine tool tests then passed, including legacy null handling, read-only access, unauthenticated denial with no service call, the original seven tool names and the exclusion of report_delivery_result.
