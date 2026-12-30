using DKH.CounterpartyService.Contracts.Counterparty.Api.PartnerRelationship.v1;
using DKH.CounterpartyService.Contracts.Counterparty.Models.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class UpdatePartnerRelationshipTermsTool
{
    [McpServerTool(Name = "update_partner_relationship_terms"), Description("Update mutable commercial terms on a partner relationship.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        PartnerRelationshipCrudService.PartnerRelationshipCrudServiceClient client,
        [Description("Partner relationship ID")] string partnerRelationshipId,
        [Description("CounterpartyTier (optional)")] string? tier = null,
        [Description("Replace commission terms")] bool changeCommissionTerms = false,
        [Description("Commission percent rate (optional)")] string? commissionPercentRate = null,
        [Description("Commission flat fee (optional)")] string? commissionFlatFee = null,
        [Description("Commission currency (optional)")] string? commissionCurrency = null,
        [Description("Commission note (optional)")] string? commissionNote = null,
        [Description("Replace exclusivity terms")] bool changeExclusivityTerms = false,
        [Description("Whether relationship is exclusive")] bool isExclusive = false,
        [Description("Exclusivity scope (optional)")] string? exclusivityScope = null,
        [Description("Exclusivity note (optional)")] string? exclusivityNote = null,
        [Description("Verified partner badge eligibility override (optional)")] bool? isVerifiedPartnerBadgeEligible = null,
        [Description("Self-claimed reviews disabled override (optional)")] bool? selfClaimedReviewsDisabled = null,
        [Description("Replace contract document IDs")] bool changeContractDocumentIds = false,
        [Description("Contract document IDs as JSON array or CSV")] string? contractDocumentIds = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (changeCommissionTerms
            || !string.IsNullOrWhiteSpace(commissionPercentRate)
            || !string.IsNullOrWhiteSpace(commissionFlatFee)
            || !string.IsNullOrWhiteSpace(commissionCurrency)
            || !string.IsNullOrWhiteSpace(commissionNote))
        {
            return McpProtoHelper.FormatError(
                "Legacy commission terms are retired. Create a versioned PartnerCommercialAgreement instead.");
        }

        var request = new UpdatePartnerRelationshipTermsRequest
        {
            PartnerRelationshipId = CounterpartyToolInput.ToGuid(partnerRelationshipId),
            Tier = CounterpartyToolInput.ParseOptionalEnum<CounterpartyTier>(tier, out var error),
            ChangeExclusivityTerms = changeExclusivityTerms,
            IsExclusive = isExclusive,
            ExclusivityScope = CounterpartyToolInput.OptionalString(exclusivityScope),
            ExclusivityNote = CounterpartyToolInput.OptionalString(exclusivityNote),
            IsVerifiedPartnerBadgeEligible = isVerifiedPartnerBadgeEligible,
            SelfClaimedReviewsDisabled = selfClaimedReviewsDisabled,
            ChangeContractDocumentIds = changeContractDocumentIds,
        };
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        request.ContractDocumentIds.Add(CounterpartyToolInput.ParseGuidList(contractDocumentIds, nameof(contractDocumentIds), out error));
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.UpdatePartnerRelationshipTermsAsync(request, cancellationToken: cancellationToken);
        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapPartnerRelationship(response));
    }
}
