using DKH.StaffService.Contracts.Services.V1;
using StaffGrpc = DKH.StaffService.Contracts.Services.V1.Staff;

namespace DKH.McpGateway.Application.Tools.Staff;

[McpServerToolType]
public static class GetCurrentCashierShiftTool
{
    [McpServerTool(Name = "get_current_cashier_shift"), Description("Get the current cashier shift for an employee.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        StaffGrpc.StaffClient client,
        [Description("Employee ID")] string employeeId,
        [Description("Register ID (optional)")] string? registerId = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (!StaffToolInput.Required(employeeId, nameof(employeeId), out var error))
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.GetCurrentCashierShiftAsync(
            new GetCurrentCashierShiftRequest
            {
                EmployeeId = StaffToolInput.ToGuid(employeeId),
                RegisterId = StaffToolInput.OptionalString(registerId),
            },
            cancellationToken: cancellationToken);

        return StaffToolOutput.Json(StaffMapper.MapCashierShift(response));
    }
}
