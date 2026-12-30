using DKH.StaffService.Contracts.Services.V1;
using StaffGrpc = DKH.StaffService.Contracts.Services.V1.Staff;

namespace DKH.McpGateway.Application.Tools.Staff;

[McpServerToolType]
public static class GetOnboardingChecklistTool
{
    [McpServerTool(Name = "get_onboarding_checklist"), Description("Get an onboarding checklist by ID.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        StaffGrpc.StaffClient client,
        [Description("Checklist ID")] string checklistId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (!StaffToolInput.Required(checklistId, nameof(checklistId), out var error))
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.GetOnboardingChecklistAsync(
            new GetOnboardingChecklistRequest { Id = StaffToolInput.ToGuid(checklistId) },
            cancellationToken: cancellationToken);

        return StaffToolOutput.Json(StaffMapper.MapOnboardingChecklist(response));
    }
}
