using DKH.StaffService.Contracts.Services.V1;
using StaffGrpc = DKH.StaffService.Contracts.Services.V1.Staff;

namespace DKH.McpGateway.Application.Tools.Staff;

[McpServerToolType]
public static class GetDepartmentTool
{
    [McpServerTool(Name = "get_department"), Description("Get a staff department by ID.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        StaffGrpc.StaffClient client,
        [Description("Department ID")] string departmentId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (!StaffToolInput.Required(departmentId, nameof(departmentId), out var error))
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.GetDepartmentAsync(
            new GetDepartmentRequest { Id = StaffToolInput.ToGuid(departmentId) },
            cancellationToken: cancellationToken);

        return StaffToolOutput.Json(StaffMapper.MapDepartment(response));
    }
}
