using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class ListCounterpartyAuditLogTool
{
    [McpServerTool(Name = "list_counterparty_audit_log"), Description("List synthesized audit entries with PII change keys filtered out.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        [Description("Page number")] int page = 1,
        [Description("Page size")] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var request = new ListCounterpartyAuditLogRequest
        {
            CounterpartyId = CounterpartyToolInput.ToGuid(counterpartyId),
            Pagination = CounterpartyToolInput.Page(page, pageSize),
        };
        var response = await client.ListCounterpartyAuditLogAsync(request, cancellationToken: cancellationToken);
        return CounterpartyCrudToolOutput.Json(new
        {
            entries = response.Entries.Select(CounterpartyMapper.MapAuditEntry),
            page = CounterpartyMapper.MapPage(response.Metadata, request.Pagination.Page, request.Pagination.PageSize),
        });
    }
}
