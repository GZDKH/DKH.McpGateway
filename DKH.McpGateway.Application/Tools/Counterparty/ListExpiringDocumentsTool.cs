using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;
using DKH.CounterpartyService.Contracts.Counterparty.Models.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class ListExpiringDocumentsTool
{
    [McpServerTool(Name = "list_expiring_documents"), Description("List non-rejected documents expiring within the next N days.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Days ahead window (1..365)")] int daysAhead = 30,
        [Description("CounterpartyDocumentKind filter (optional)")] string? kind = null,
        [Description("Page number")] int page = 1,
        [Description("Page size")] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var request = new ListExpiringDocumentsRequest
        {
            DaysAhead = Math.Clamp(daysAhead, 1, 365),
            Kind = CounterpartyToolInput.ParseOptionalEnum<CounterpartyDocumentKind>(kind, out var error),
            Pagination = CounterpartyToolInput.Page(page, pageSize),
        };
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.ListExpiringDocumentsAsync(request, cancellationToken: cancellationToken);
        return CounterpartyCrudToolOutput.Json(new
        {
            items = response.Items.Select(CounterpartyMapper.MapDocument),
            page = CounterpartyMapper.MapPage(response.Metadata, request.Pagination.Page, request.Pagination.PageSize),
        });
    }
}
