using DKH.StaffService.Contracts.Models.V1;
using DKH.StaffService.Contracts.Services.V1;
using StaffGrpc = DKH.StaffService.Contracts.Services.V1.Staff;

namespace DKH.McpGateway.Application.Tools.Staff;

[McpServerToolType]
public static class ListEmployeesTool
{
    [McpServerTool(Name = "list_employees"), Description("List employees. Personal names, emails, and Keycloak user IDs are omitted.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        StaffGrpc.StaffClient client,
        [Description("Department ID filter (optional)")] string? departmentId = null,
        [Description("Manager employee ID filter (optional)")] string? managerId = null,
        [Description("EmploymentStatus filter (optional)")] string? status = null,
        [Description("Page number")] int page = 1,
        [Description("Page size")] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var request = new ListEmployeesRequest
        {
            Pagination = StaffToolInput.Page(page, pageSize),
            DepartmentId = StaffToolInput.ToGuidOrNull(departmentId),
            ManagerId = StaffToolInput.ToGuidOrNull(managerId),
            Status = StaffToolInput.ParseOptionalEnum<EmploymentStatus>(status, out var error),
        };
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.ListEmployeesAsync(request, cancellationToken: cancellationToken);
        return StaffToolOutput.Json(new
        {
            items = response.Items.Select(StaffMapper.MapEmployee),
            metadata = StaffMapper.MapPage(response.Metadata, request.Pagination.Page, request.Pagination.PageSize),
        });
    }
}
