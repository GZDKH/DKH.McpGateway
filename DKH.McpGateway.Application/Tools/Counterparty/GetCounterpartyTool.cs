using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class GetCounterpartyTool
{
    [McpServerTool(Name = "get_counterparty"), Description("Get a counterparty by ID with PII fields omitted from the response.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (string.IsNullOrWhiteSpace(counterpartyId))
        {
            return McpProtoHelper.FormatError("counterpartyId is required");
        }

        var response = await client.GetCounterpartyAsync(
            new GetCounterpartyRequest { Id = CounterpartyToolInput.ToGuid(counterpartyId) },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapCounterparty(response));
    }
}
