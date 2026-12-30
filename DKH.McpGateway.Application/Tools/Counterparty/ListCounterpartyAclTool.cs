using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class ListCounterpartyAclTool
{
    [McpServerTool(Name = "list_counterparty_acl"), Description("List ACL entries for a counterparty.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var response = await client.ListCounterpartyAclAsync(
            new ListCounterpartyAclRequest { CounterpartyId = CounterpartyToolInput.ToGuid(counterpartyId) },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(new { entries = response.Entries.Select(CounterpartyMapper.MapAcl) });
    }
}
