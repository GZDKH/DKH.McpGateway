using DKH.CounterpartyService.Contracts.Counterparty.Api.PartnerRelationship.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class ReactivatePartnerRelationshipTool
{
    [McpServerTool(Name = "reactivate_partner_relationship"), Description("Reactivate a suspended partner relationship.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        PartnerRelationshipCrudService.PartnerRelationshipCrudServiceClient client,
        [Description("Partner relationship ID")] string partnerRelationshipId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        var response = await client.ReactivatePartnerRelationshipAsync(
            new ReactivatePartnerRelationshipRequest { PartnerRelationshipId = CounterpartyToolInput.ToGuid(partnerRelationshipId) },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapPartnerRelationship(response));
    }
}
