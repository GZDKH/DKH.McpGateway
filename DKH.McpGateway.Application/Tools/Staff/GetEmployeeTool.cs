using DKH.StaffService.Contracts.Services.V1;
using StaffGrpc = DKH.StaffService.Contracts.Services.V1.Staff;

namespace DKH.McpGateway.Application.Tools.Staff;

[McpServerToolType]
public static class GetEmployeeTool
{
    [McpServerTool(Name = "get_employee"), Description("Get an employee by ID. Personal name, email, and Keycloak user ID are omitted.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        StaffGrpc.StaffClient client,
        [Description("Employee ID")] string employeeId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (!StaffToolInput.Required(employeeId, nameof(employeeId), out var error))
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.GetEmployeeAsync(
            new GetEmployeeRequest { Id = StaffToolInput.ToGuid(employeeId) },
            cancellationToken: cancellationToken);

        return StaffToolOutput.Json(StaffMapper.MapEmployee(response));
    }
}
