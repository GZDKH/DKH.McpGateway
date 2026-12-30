using DKH.StaffService.Contracts.Models.V1;
using DKH.StaffService.Contracts.Services.V1;
using StaffGrpc = DKH.StaffService.Contracts.Services.V1.Staff;

namespace DKH.McpGateway.Application.Tools.Staff;

[McpServerToolType]
public static class OpenWorkingShiftTool
{
    [McpServerTool(Name = "open_working_shift"), Description("Open a working shift for an employee.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        StaffGrpc.StaffClient client,
        [Description("Employee ID")] string employeeId,
        [Description("WorkingShiftModule")] string module,
        [Description("Location context ID (optional)")] string? locationContextId = null,
        [Description("Location context name (optional)")] string? locationContextName = null,
        [Description("Device ID (optional)")] string? deviceId = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (!StaffToolInput.Required(employeeId, nameof(employeeId), out var error))
        {
            return McpProtoHelper.FormatError(error);
        }

        var parsedModule = StaffToolInput.ParseRequiredEnum<WorkingShiftModule>(module, nameof(module), out error);
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.OpenWorkingShiftAsync(
            new OpenWorkingShiftRequest
            {
                EmployeeId = StaffToolInput.ToGuid(employeeId),
                LocationContextId = StaffToolInput.OptionalString(locationContextId),
                LocationContextName = StaffToolInput.OptionalString(locationContextName),
                Module = parsedModule,
                DeviceId = StaffToolInput.OptionalString(deviceId),
            },
            cancellationToken: cancellationToken);

        return StaffToolOutput.Json(StaffMapper.MapWorkingShift(response));
    }
}
