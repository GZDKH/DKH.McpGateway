using DKH.StaffService.Contracts.Models.V1;
using DKH.StaffService.Contracts.Services.V1;
using StaffGrpc = DKH.StaffService.Contracts.Services.V1.Staff;

namespace DKH.McpGateway.Application.Tools.Staff;

[McpServerToolType]
public static class ListDevicePresencesTool
{
    [McpServerTool(Name = "list_device_presences"), Description("List device presence records.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        StaffGrpc.StaffClient client,
        [Description("PresenceAppKind filter (optional)")] string? appKind = null,
        [Description("WorkingShiftModule filter (optional)")] string? module = null,
        [Description("Location context ID filter (optional)")] string? locationContextId = null,
        [Description("Include offline presence rows")] bool includeOffline = false,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var request = new ListDevicePresencesRequest
        {
            AppKind = StaffToolInput.ParseOptionalEnum<PresenceAppKind>(appKind, out var error),
            Module = StaffToolInput.ParseOptionalEnum<WorkingShiftModule>(module, out var moduleError),
            LocationContextId = StaffToolInput.OptionalString(locationContextId),
            IncludeOffline = includeOffline,
        };
        if (error is not null || moduleError is not null)
        {
            return McpProtoHelper.FormatError(error ?? moduleError ?? "filter value is invalid");
        }

        var response = await client.ListDevicePresencesAsync(request, cancellationToken: cancellationToken);
        return StaffToolOutput.Json(new { items = response.Items.Select(StaffMapper.MapDevicePresence) });
    }
}
