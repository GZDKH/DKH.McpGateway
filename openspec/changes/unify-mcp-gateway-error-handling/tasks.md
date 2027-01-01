# Tasks: Unify McpGateway Error Handling, Localizer DI, and Tool Input Parsing

Linked issue: `gzdkh/gateways/DKH.McpGateway#48`

- [x] 1.1 Create `McpGatewayErrorCodes`, `McpGatewayErrorMessageKeys`, `McpGatewayErrorMessageCatalog` (`FrozenDictionary` `en-US`), and `McpGatewayErrors` in `DKH.McpGateway.Application/Errors/` and register `IPlatformErrorMessageLocalizer` in `DKH.McpGateway.Application/ConfigureServices.cs`. (Evidence: `tests/DKH.McpGateway.Tests/Errors/McpGatewayErrorsTests.cs`)
- [x] 1.2 Migrate all 6 raw `InvalidOperationException` throws in `DKH.McpGateway.Api/McpOAuthAuthentication.cs` onto `McpGatewayErrors` and update `tests/DKH.McpGateway.Tests/Auth/McpOAuthAuthenticationTests.cs` covering both allowed and fail-closed OAuth configuration cases. (Evidence: `tests/DKH.McpGateway.Tests/Auth/McpOAuthAuthenticationTests.cs`, `tests/DKH.McpGateway.Tests/Errors/McpGatewayErrorsTests.cs`)
- [x] 1.3 Extract shared `DKH.McpGateway.Application/Tools/Common/McpToolInput.cs` with cached `FrozenDictionary` / `stackalloc` enum lookup and delegate `CounterpartyToolInput` and `EngagementToolInput` to it. (Evidence: `tests/DKH.McpGateway.Tests/Errors/McpGatewayErrorsTests.cs`)
- [ ] 1.4 Complete independent review, Ready MR CI qualification, merge, and protected `main` delivery verification.
