using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;
using DKH.CounterpartyService.Contracts.Counterparty.Models.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class ListCounterpartyDocumentsTool
{
    [McpServerTool(Name = "list_counterparty_documents"), Description("List documents for a counterparty.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        [Description("CounterpartyDocumentKind filter (optional)")] string? kind = null,
        [Description("DocumentVerificationStatus filter (optional)")] string? verificationStatus = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var request = new ListCounterpartyDocumentsRequest
        {
            CounterpartyId = CounterpartyToolInput.ToGuid(counterpartyId),
            Kind = CounterpartyToolInput.ParseOptionalEnum<CounterpartyDocumentKind>(kind, out var error),
        };
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        request.VerificationStatus = CounterpartyToolInput.ParseOptionalEnum<DocumentVerificationStatus>(verificationStatus, out error);
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.ListCounterpartyDocumentsAsync(request, cancellationToken: cancellationToken);
        return CounterpartyCrudToolOutput.Json(new { items = response.Items.Select(CounterpartyMapper.MapDocument) });
    }
}
