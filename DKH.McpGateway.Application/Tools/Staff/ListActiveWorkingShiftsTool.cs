using DKH.StaffService.Contracts.Models.V1;
using DKH.StaffService.Contracts.Services.V1;
using StaffGrpc = DKH.StaffService.Contracts.Services.V1.Staff;

namespace DKH.McpGateway.Application.Tools.Staff;

[McpServerToolType]
public static class ListActiveWorkingShiftsTool
{
    [McpServerTool(Name = "list_active_working_shifts"), Description("List active working shifts.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        StaffGrpc.StaffClient client,
        [Description("WorkingShiftModule filter (optional)")] string? module = null,
        [Description("Location context ID filter (optional)")] string? locationContextId = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var request = new ListActiveWorkingShiftsRequest
        {
            Module = StaffToolInput.ParseOptionalEnum<WorkingShiftModule>(module, out var error),
            LocationContextId = StaffToolInput.OptionalString(locationContextId),
        };
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.ListActiveWorkingShiftsAsync(request, cancellationToken: cancellationToken);
        return StaffToolOutput.Json(new { items = response.Items.Select(StaffMapper.MapWorkingShift) });
    }
}
