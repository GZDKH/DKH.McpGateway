using DKH.StaffService.Contracts.Services.V1;
using StaffGrpc = DKH.StaffService.Contracts.Services.V1.Staff;

namespace DKH.McpGateway.Application.Tools.Staff;

[McpServerToolType]
public static class GetEmployeeOnboardingChecklistTool
{
    [McpServerTool(Name = "get_employee_onboarding_checklist"), Description("Get the onboarding checklist for an employee.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        StaffGrpc.StaffClient client,
        [Description("Employee ID")] string employeeId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (!StaffToolInput.Required(employeeId, nameof(employeeId), out var error))
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.GetEmployeeOnboardingChecklistAsync(
            new GetEmployeeOnboardingChecklistRequest { EmployeeId = StaffToolInput.ToGuid(employeeId) },
            cancellationToken: cancellationToken);

        return StaffToolOutput.Json(StaffMapper.MapOnboardingChecklist(response));
    }
}
