using DKH.CustomsService.Contracts.Duty.Api.V2;
using DKH.CustomsService.Contracts.DutyRule.Models.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class CreateDutyRuleTool
{
    [McpServerTool(Name = "create_duty_rule"), Description("Create a customs duty rule.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        DutyService.DutyServiceClient client,
        [Description("DutyRuleType enum name")] string ruleType,
        [Description("HS code prefix")] string hsCodePrefix,
        [Description("Destination country code")] string destinationCountry,
        [Description("Percent of value as invariant decimal string")] string percentOfValue,
        [Description("Fixed amount per unit as invariant decimal string")] string fixedAmountPerUnit,
        [Description("ISO-4217 currency code")] string currency,
        [Description("Optional nomenclature system code; empty means WCO")] string? systemCode = null,
        [Description("Optional origin country code; empty means MFN")] string? originCountry = null,
        [Description("Optional ISO-8601 valid-from timestamp")] string? validFrom = null,
        [Description("Optional ISO-8601 valid-until timestamp")] string? validUntil = null,
        [Description("Legal reference")] string? legalReference = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (!CustomsToolInput.TryParseEnum<DutyRuleType>(ruleType, out var parsedRuleType))
        {
            return McpProtoHelper.FormatError("ruleType is invalid");
        }

        if (string.IsNullOrWhiteSpace(hsCodePrefix))
        {
            return McpProtoHelper.FormatError("hsCodePrefix is required");
        }

        if (string.IsNullOrWhiteSpace(destinationCountry))
        {
            return McpProtoHelper.FormatError("destinationCountry is required");
        }

        var request = new CreateDutyRuleRequest
        {
            RuleType = parsedRuleType,
            SystemCode = systemCode ?? string.Empty,
            HsCodePrefix = hsCodePrefix,
            DestinationCountry = destinationCountry,
            OriginCountry = originCountry ?? string.Empty,
            PercentOfValue = percentOfValue ?? string.Empty,
            FixedAmountPerUnit = fixedAmountPerUnit ?? string.Empty,
            Currency = currency ?? string.Empty,
            ValidFrom = CustomsToolInput.ParseTimestamp(validFrom),
            ValidUntil = CustomsToolInput.ParseTimestamp(validUntil),
            LegalReference = legalReference ?? string.Empty,
        };

        var rule = await client.CreateDutyRuleAsync(request, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(CustomsMapper.MapDutyRule(rule), McpJsonDefaults.Options);
    }
}
