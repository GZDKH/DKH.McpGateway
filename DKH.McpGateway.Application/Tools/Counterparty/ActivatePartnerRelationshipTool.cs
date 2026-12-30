using DKH.CounterpartyService.Contracts.Counterparty.Api.PartnerRelationship.v1;
using DKH.CounterpartyService.Contracts.Counterparty.Models.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class ActivatePartnerRelationshipTool
{
    [McpServerTool(Name = "activate_partner_relationship"), Description("Activate a partner relationship for a counterparty.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        PartnerRelationshipCrudService.PartnerRelationshipCrudServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        [Description("CounterpartyTier")] string tier,
        [Description("Verified contract document IDs as JSON array or CSV")] string contractDocumentIds,
        [Description("Commission percent rate (optional)")] string? commissionPercentRate = null,
        [Description("Commission flat fee (optional)")] string? commissionFlatFee = null,
        [Description("Commission currency (optional)")] string? commissionCurrency = null,
        [Description("Commission note (optional)")] string? commissionNote = null,
        [Description("Whether the relationship is exclusive")] bool isExclusive = false,
        [Description("Exclusivity scope (optional)")] string? exclusivityScope = null,
        [Description("Exclusivity note (optional)")] string? exclusivityNote = null,
        [Description("Verified partner badge eligibility flag")] bool isVerifiedPartnerBadgeEligible = false,
        [Description("Disable self-claimed reviews flag")] bool selfClaimedReviewsDisabled = false,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (!string.IsNullOrWhiteSpace(commissionPercentRate)
            || !string.IsNullOrWhiteSpace(commissionFlatFee)
            || !string.IsNullOrWhiteSpace(commissionCurrency)
            || !string.IsNullOrWhiteSpace(commissionNote))
        {
            return McpProtoHelper.FormatError(
                "Legacy commission terms are retired. Create a versioned PartnerCommercialAgreement instead.");
        }

        if (!CounterpartyToolInput.TryParseEnum<CounterpartyTier>(tier, out var parsedTier))
        {
            return McpProtoHelper.FormatError("tier is invalid");
        }

        var request = new ActivatePartnerRelationshipRequest
        {
            CounterpartyId = CounterpartyToolInput.ToGuid(counterpartyId),
            Tier = parsedTier,
            IsExclusive = isExclusive,
            ExclusivityScope = CounterpartyToolInput.OptionalString(exclusivityScope),
            ExclusivityNote = CounterpartyToolInput.OptionalString(exclusivityNote),
            IsVerifiedPartnerBadgeEligible = isVerifiedPartnerBadgeEligible,
            SelfClaimedReviewsDisabled = selfClaimedReviewsDisabled,
        };
        request.ContractDocumentIds.Add(CounterpartyToolInput.ParseGuidList(contractDocumentIds, nameof(contractDocumentIds), out var error));
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.ActivatePartnerRelationshipAsync(request, cancellationToken: cancellationToken);
        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapPartnerRelationship(response));
    }
}
