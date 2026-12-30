using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class RevokeCounterpartyAccessTool
{
    [McpServerTool(Name = "revoke_counterparty_access"), Description("Revoke a user's ACL permission on a counterparty.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        [Description("User ID")] string userId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        await client.RevokeCounterpartyAccessAsync(
            new RevokeCounterpartyAccessRequest
            {
                CounterpartyId = CounterpartyToolInput.ToGuid(counterpartyId),
                UserId = CounterpartyToolInput.ToGuid(userId),
            },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(new { revoked = true, counterpartyId, userId });
    }
}
