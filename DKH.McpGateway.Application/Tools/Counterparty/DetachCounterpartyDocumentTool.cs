using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class DetachCounterpartyDocumentTool
{
    [McpServerTool(Name = "detach_counterparty_document"), Description("Detach a document row from a counterparty.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Document row ID")] string documentId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        await client.DetachCounterpartyDocumentAsync(
            new DetachCounterpartyDocumentRequest { DocumentId = CounterpartyToolInput.ToGuid(documentId) },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(new { detached = true, documentId });
    }
}
