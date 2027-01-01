## ADDED Requirements

### Requirement: Broadcast attempt visibility
The gateway SHALL expose a supplied delivery attempt as deliveryAttemptId on the existing authorized admin MCP broadcast tool responses. It SHALL preserve older responses and access restrictions.

#### Scenario: Claimed delivery
- **WHEN** the producer supplies a delivery attempt
- **THEN** the response includes its original string, independently of the broadcast and provider IDs

#### Scenario: Unclaimed delivery
- **WHEN** the producer omits the field
- **THEN** the original response has no deliveryAttemptId and keeps the original identifiers

#### Scenario: Access restrictions
- **WHEN** a caller lacks the required authorization
- **THEN** the change grants no additional access to broadcast operations
