using DKH.CustomsService.Contracts.Duty.Api.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class UpdateDutyRuleTool
{
    [McpServerTool(Name = "update_duty_rule"), Description("Update mutable fields on a customs duty rule.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        DutyService.DutyServiceClient client,
        [Description("Duty rule ID")] string id,
        [Description("Percent of value as invariant decimal string")] string? percentOfValue = null,
        [Description("Fixed amount per unit as invariant decimal string")] string? fixedAmountPerUnit = null,
        [Description("ISO-4217 currency code")] string? currency = null,
        [Description("Optional ISO-8601 valid-from timestamp")] string? validFrom = null,
        [Description("Optional ISO-8601 valid-until timestamp")] string? validUntil = null,
        [Description("Clear valid-until timestamp")] bool clearValidUntil = false,
        [Description("Legal reference")] string? legalReference = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(id))
        {
            return McpProtoHelper.FormatError("id is required");
        }

        var request = new UpdateDutyRuleRequest
        {
            Id = id,
            PercentOfValue = percentOfValue ?? string.Empty,
            FixedAmountPerUnit = fixedAmountPerUnit ?? string.Empty,
            Currency = currency ?? string.Empty,
            ValidFrom = CustomsToolInput.ParseTimestamp(validFrom),
            ValidUntil = CustomsToolInput.ParseTimestamp(validUntil),
            ClearValidUntil = clearValidUntil,
            LegalReference = legalReference ?? string.Empty,
        };

        var rule = await client.UpdateDutyRuleAsync(request, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(CustomsMapper.MapDutyRule(rule), McpJsonDefaults.Options);
    }
}
