using DKH.StaffService.Contracts.Services.V1;
using StaffGrpc = DKH.StaffService.Contracts.Services.V1.Staff;

namespace DKH.McpGateway.Application.Tools.Staff;

[McpServerToolType]
public static class ListActiveCashierShiftsTool
{
    [McpServerTool(Name = "list_active_cashier_shifts"), Description("List active cashier shifts.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        StaffGrpc.StaffClient client,
        [Description("Location context ID filter (optional)")] string? locationContextId = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var response = await client.ListActiveCashierShiftsAsync(
            new ListActiveCashierShiftsRequest { LocationContextId = StaffToolInput.OptionalString(locationContextId) },
            cancellationToken: cancellationToken);

        return StaffToolOutput.Json(new { items = response.Items.Select(StaffMapper.MapCashierShift) });
    }
}
