using DKH.StaffService.Contracts.Models.V1;
using DKH.StaffService.Contracts.Services.V1;
using StaffGrpc = DKH.StaffService.Contracts.Services.V1.Staff;

namespace DKH.McpGateway.Application.Tools.Staff;

[McpServerToolType]
public static class GetCurrentWorkingShiftTool
{
    [McpServerTool(Name = "get_current_working_shift"), Description("Get the current working shift for an employee and module.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        StaffGrpc.StaffClient client,
        [Description("Employee ID")] string employeeId,
        [Description("WorkingShiftModule")] string module,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (!StaffToolInput.Required(employeeId, nameof(employeeId), out var error))
        {
            return McpProtoHelper.FormatError(error);
        }

        var parsedModule = StaffToolInput.ParseRequiredEnum<WorkingShiftModule>(module, nameof(module), out error);
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.GetCurrentWorkingShiftAsync(
            new GetCurrentWorkingShiftRequest
            {
                EmployeeId = StaffToolInput.ToGuid(employeeId),
                Module = parsedModule,
            },
            cancellationToken: cancellationToken);

        return StaffToolOutput.Json(StaffMapper.MapWorkingShift(response));
    }
}
