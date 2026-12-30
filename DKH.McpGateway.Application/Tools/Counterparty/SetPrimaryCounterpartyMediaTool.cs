using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class SetPrimaryCounterpartyMediaTool
{
    [McpServerTool(Name = "set_primary_counterparty_media"), Description("Promote a media row to primary.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Media row ID")] string mediaId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        var response = await client.SetPrimaryCounterpartyMediaAsync(
            new SetPrimaryCounterpartyMediaRequest { MediaId = CounterpartyToolInput.ToGuid(mediaId) },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapMedia(response));
    }
}
