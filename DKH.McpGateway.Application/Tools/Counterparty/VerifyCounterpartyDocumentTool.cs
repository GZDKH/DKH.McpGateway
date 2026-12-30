using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class VerifyCounterpartyDocumentTool
{
    [McpServerTool(Name = "verify_counterparty_document"), Description("Mark a counterparty document as verified.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Document row ID")] string documentId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        var response = await client.VerifyCounterpartyDocumentAsync(
            new VerifyCounterpartyDocumentRequest { DocumentId = CounterpartyToolInput.ToGuid(documentId) },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapDocument(response));
    }
}
