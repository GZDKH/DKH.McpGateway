using DKH.StaffService.Contracts.Services.V1;
using StaffGrpc = DKH.StaffService.Contracts.Services.V1.Staff;

namespace DKH.McpGateway.Application.Tools.Staff;

[McpServerToolType]
public static class ListDepartmentsTool
{
    [McpServerTool(Name = "list_departments"), Description("List staff departments.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        StaffGrpc.StaffClient client,
        [Description("Parent department ID filter (optional)")] string? parentDepartmentId = null,
        [Description("Include all departments instead of only roots")] bool includeAll = false,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var response = await client.ListDepartmentsAsync(
            new ListDepartmentsRequest
            {
                ParentDepartmentId = StaffToolInput.ToGuidOrNull(parentDepartmentId),
                IncludeAll = includeAll,
            },
            cancellationToken: cancellationToken);

        return StaffToolOutput.Json(new { items = response.Items.Select(StaffMapper.MapDepartment) });
    }
}
