using DKH.CounterpartyService.Contracts.Counterparty.Api.PartnerRelationship.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class SuspendPartnerRelationshipTool
{
    [McpServerTool(Name = "suspend_partner_relationship"), Description("Suspend an active partner relationship.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        PartnerRelationshipCrudService.PartnerRelationshipCrudServiceClient client,
        [Description("Partner relationship ID")] string partnerRelationshipId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        var response = await client.SuspendPartnerRelationshipAsync(
            new SuspendPartnerRelationshipRequest { PartnerRelationshipId = CounterpartyToolInput.ToGuid(partnerRelationshipId) },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapPartnerRelationship(response));
    }
}
