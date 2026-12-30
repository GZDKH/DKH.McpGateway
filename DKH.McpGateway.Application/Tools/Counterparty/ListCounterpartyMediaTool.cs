using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;
using DKH.CounterpartyService.Contracts.Counterparty.Models.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class ListCounterpartyMediaTool
{
    [McpServerTool(Name = "list_counterparty_media"), Description("List media rows for a counterparty.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        [Description("CounterpartyMediaKind filter (optional)")] string? kind = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var request = new ListCounterpartyMediaRequest
        {
            CounterpartyId = CounterpartyToolInput.ToGuid(counterpartyId),
            Kind = CounterpartyToolInput.ParseOptionalEnum<CounterpartyMediaKind>(kind, out var error),
        };
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.ListCounterpartyMediaAsync(request, cancellationToken: cancellationToken);
        return CounterpartyCrudToolOutput.Json(new { items = response.Items.Select(CounterpartyMapper.MapMedia) });
    }
}
