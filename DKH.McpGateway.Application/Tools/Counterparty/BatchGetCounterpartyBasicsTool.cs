using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class BatchGetCounterpartyBasicsTool
{
    [McpServerTool(Name = "batch_get_counterparty_basics"), Description("Fetch lightweight non-PII counterparty basics for up to 1000 IDs.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Counterparty IDs as JSON array or CSV")] string ids,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var request = new BatchGetCounterpartyBasicsRequest();
        request.Ids.Add(CounterpartyToolInput.ParseGuidList(ids, nameof(ids), out var error));
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.BatchGetCounterpartyBasicsAsync(request, cancellationToken: cancellationToken);
        return CounterpartyCrudToolOutput.Json(new { basics = response.Basics.Select(CounterpartyMapper.MapBasics) });
    }
}
