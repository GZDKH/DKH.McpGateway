using DKH.CounterpartyService.Contracts.Counterparty.Api.PartnerRelationship.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class TerminatePartnerRelationshipTool
{
    [McpServerTool(Name = "terminate_partner_relationship"), Description("Terminate a partner relationship.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        PartnerRelationshipCrudService.PartnerRelationshipCrudServiceClient client,
        [Description("Partner relationship ID")] string partnerRelationshipId,
        [Description("Termination reason (optional)")] string? reason = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        var response = await client.TerminatePartnerRelationshipAsync(
            new TerminatePartnerRelationshipRequest
            {
                PartnerRelationshipId = CounterpartyToolInput.ToGuid(partnerRelationshipId),
                Reason = CounterpartyToolInput.OptionalString(reason),
            },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapPartnerRelationship(response));
    }
}
