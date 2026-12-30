using DKH.CounterpartyService.Contracts.Counterparty.Api.PartnerRelationship.v1;
using DKH.CounterpartyService.Contracts.Counterparty.Models.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class ListPartnerRelationshipsByCounterpartyTool
{
    [McpServerTool(Name = "list_partner_relationships_by_counterparty"), Description("List partner relationship rows for a counterparty.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        PartnerRelationshipCrudService.PartnerRelationshipCrudServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        [Description("PartnerRelationshipStatus filter (optional)")] string? status = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var request = new ListPartnerRelationshipsByCounterpartyRequest
        {
            CounterpartyId = CounterpartyToolInput.ToGuid(counterpartyId),
            Status = CounterpartyToolInput.ParseOptionalEnum<PartnerRelationshipStatus>(status, out var error),
        };
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.ListPartnerRelationshipsByCounterpartyAsync(request, cancellationToken: cancellationToken);
        return CounterpartyCrudToolOutput.Json(new { items = response.Items.Select(CounterpartyMapper.MapPartnerRelationship) });
    }
}
