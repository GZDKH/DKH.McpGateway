using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;
using DKH.CounterpartyService.Contracts.Counterparty.Models.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class ListCounterpartiesTool
{
    [McpServerTool(Name = "list_counterparties"), Description(
        "List counterparties with optional filters. PII fields are omitted from every item.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Roles filter as JSON array or CSV (optional)")] string? roles = null,
        [Description("CounterpartyKind filter (optional)")] string? kind = null,
        [Description("CounterpartyStatus filter (optional)")] string? status = null,
        [Description("Search term (optional; response still omits PII)")] string? search = null,
        [Description("CounterpartyTier filter (optional)")] string? tier = null,
        [Description("PartnerRelationshipStatus filter (optional)")] string? partnerStatus = null,
        [Description("Minimum days since last order; 0 disables filter")] int minDaysSinceLastOrder = 0,
        [Description("Page number")] int page = 1,
        [Description("Page size")] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var request = new ListCounterpartiesRequest
        {
            Pagination = CounterpartyToolInput.Page(page, pageSize),
            Search = CounterpartyToolInput.OptionalString(search),
            MinDaysSinceLastOrder = Math.Max(minDaysSinceLastOrder, 0),
        };

        request.Roles.Add(CounterpartyToolInput.ParseEnumList<CounterpartyRole>(roles, nameof(roles), out var error));
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        request.Kind = CounterpartyToolInput.ParseOptionalEnum<CounterpartyKind>(kind, out error);
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        request.Status = CounterpartyToolInput.ParseOptionalEnum<CounterpartyStatus>(status, out error);
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        request.Tier = CounterpartyToolInput.ParseOptionalEnum<CounterpartyTier>(tier, out error);
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        request.PartnerStatus = CounterpartyToolInput.ParseOptionalEnum<PartnerRelationshipStatus>(partnerStatus, out error);
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.ListCounterpartiesAsync(request, cancellationToken: cancellationToken);
        return CounterpartyCrudToolOutput.Json(new
        {
            items = response.Items.Select(CounterpartyMapper.MapCounterparty),
            page = CounterpartyMapper.MapPage(response.Metadata, request.Pagination.Page, request.Pagination.PageSize),
        });
    }
}
