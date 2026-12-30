using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;
using DKH.CounterpartyService.Contracts.Counterparty.Models.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class GrantCounterpartyAccessTool
{
    [McpServerTool(Name = "grant_counterparty_access"), Description("Grant or update a user's ACL permission on a counterparty.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        [Description("User ID")] string userId,
        [Description("CounterpartyAclPermissionLevel")] string permissionLevel,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (!CounterpartyToolInput.TryParseEnum<CounterpartyAclPermissionLevel>(permissionLevel, out var level))
        {
            return McpProtoHelper.FormatError("permissionLevel is invalid");
        }

        var response = await client.GrantCounterpartyAccessAsync(
            new GrantCounterpartyAccessRequest
            {
                CounterpartyId = CounterpartyToolInput.ToGuid(counterpartyId),
                UserId = CounterpartyToolInput.ToGuid(userId),
                PermissionLevel = level,
            },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapAcl(response));
    }
}
