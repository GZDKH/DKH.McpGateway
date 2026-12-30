using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class RejectCounterpartyDocumentTool
{
    [McpServerTool(Name = "reject_counterparty_document"), Description("Reject a counterparty document with an optional reason.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Document row ID")] string documentId,
        [Description("Rejection reason (optional)")] string? reason = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        var response = await client.RejectCounterpartyDocumentAsync(
            new RejectCounterpartyDocumentRequest
            {
                DocumentId = CounterpartyToolInput.ToGuid(documentId),
                Reason = CounterpartyToolInput.OptionalString(reason),
            },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapDocument(response));
    }
}
