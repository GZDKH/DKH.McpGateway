using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class DetachCounterpartyMediaTool
{
    [McpServerTool(Name = "detach_counterparty_media"), Description("Detach a media reference from a counterparty.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Media row ID")] string mediaId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        await client.DetachCounterpartyMediaAsync(
            new DetachCounterpartyMediaRequest { MediaId = CounterpartyToolInput.ToGuid(mediaId) },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(new { detached = true, mediaId });
    }
}
