using DKH.StaffService.Contracts.Services.V1;
using StaffGrpc = DKH.StaffService.Contracts.Services.V1.Staff;

namespace DKH.McpGateway.Application.Tools.Staff;

[McpServerToolType]
public static class CloseWorkingShiftTool
{
    [McpServerTool(Name = "close_working_shift"), Description("Close a working shift.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        StaffGrpc.StaffClient client,
        [Description("Working shift ID")] string shiftId,
        [Description("Employee ID closing the shift")] string closedByEmployeeId,
        [Description("Close note (optional)")] string? closeNote = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (!StaffToolInput.Required(shiftId, nameof(shiftId), out var error) ||
            !StaffToolInput.Required(closedByEmployeeId, nameof(closedByEmployeeId), out error))
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.CloseWorkingShiftAsync(
            new CloseWorkingShiftRequest
            {
                ShiftId = StaffToolInput.ToGuid(shiftId),
                ClosedByEmployeeId = StaffToolInput.ToGuid(closedByEmployeeId),
                CloseNote = StaffToolInput.OptionalString(closeNote),
            },
            cancellationToken: cancellationToken);

        return StaffToolOutput.Json(StaffMapper.MapWorkingShift(response));
    }
}
