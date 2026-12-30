using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class GetCounterpartyBusinessRelationshipTool
{
    [McpServerTool(Name = "get_counterparty_business_relationship"), Description("Get the derived business relationship snapshot for a counterparty.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var response = await client.GetCounterpartyBusinessRelationshipAsync(
            new GetCounterpartyBusinessRelationshipRequest { CounterpartyId = CounterpartyToolInput.ToGuid(counterpartyId) },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapBusinessRelationship(response));
    }
}
