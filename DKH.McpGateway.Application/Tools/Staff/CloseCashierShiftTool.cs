using DKH.StaffService.Contracts.Services.V1;
using StaffGrpc = DKH.StaffService.Contracts.Services.V1.Staff;

namespace DKH.McpGateway.Application.Tools.Staff;

[McpServerToolType]
public static class CloseCashierShiftTool
{
    [McpServerTool(Name = "close_cashier_shift"), Description("Close a cashier shift.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        StaffGrpc.StaffClient client,
        [Description("Cashier shift ID")] string shiftId,
        [Description("Employee ID closing the shift")] string closedByEmployeeId,
        [Description("Closing cash in minor units")] long closingCashMinor = 0,
        [Description("Close note (optional)")] string? closeNote = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (!StaffToolInput.Required(shiftId, nameof(shiftId), out var error) ||
            !StaffToolInput.Required(closedByEmployeeId, nameof(closedByEmployeeId), out error))
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.CloseCashierShiftAsync(
            new CloseCashierShiftRequest
            {
                ShiftId = StaffToolInput.ToGuid(shiftId),
                ClosedByEmployeeId = StaffToolInput.ToGuid(closedByEmployeeId),
                ClosingCashMinor = closingCashMinor,
                CloseNote = StaffToolInput.OptionalString(closeNote),
            },
            cancellationToken: cancellationToken);

        return StaffToolOutput.Json(StaffMapper.MapCashierShift(response));
    }
}
