using DKH.CounterpartyService.Contracts.Counterparty.Api.PartnerRelationship.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class GetPartnerRelationshipTool
{
    [McpServerTool(Name = "get_partner_relationship"), Description("Get a partner relationship by ID.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        PartnerRelationshipCrudService.PartnerRelationshipCrudServiceClient client,
        [Description("Partner relationship ID")] string partnerRelationshipId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var response = await client.GetPartnerRelationshipAsync(
            new GetPartnerRelationshipRequest { PartnerRelationshipId = CounterpartyToolInput.ToGuid(partnerRelationshipId) },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapPartnerRelationship(response));
    }
}
