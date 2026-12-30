using DKH.CustomsService.Contracts.Duty.Api.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class ExpireDutyRuleTool
{
    [McpServerTool(Name = "expire_duty_rule"), Description("Expire a customs duty rule.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        DutyService.DutyServiceClient client,
        [Description("Duty rule ID")] string id,
        [Description("Optional ISO-8601 as-of timestamp")] string? asOfUtc = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(id))
        {
            return McpProtoHelper.FormatError("id is required");
        }

        await client.ExpireDutyRuleAsync(
            new ExpireDutyRuleRequest { Id = id, AsOfUtc = CustomsToolInput.ParseTimestamp(asOfUtc) },
            cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(new { ok = true, id }, McpJsonDefaults.Options);
    }
}
