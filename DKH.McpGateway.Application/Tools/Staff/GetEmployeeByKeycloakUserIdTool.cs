using DKH.StaffService.Contracts.Services.V1;
using Grpc.Core;
using StaffGrpc = DKH.StaffService.Contracts.Services.V1.Staff;

namespace DKH.McpGateway.Application.Tools.Staff;

[McpServerToolType]
public static class GetEmployeeByKeycloakUserIdTool
{
    [McpServerTool(Name = "get_employee_by_keycloak_user_id"), Description("Get an employee by Keycloak user ID. The lookup key is not echoed.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        StaffGrpc.StaffClient client,
        [Description("Keycloak user ID lookup key")] string keycloakUserId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (!StaffToolInput.Required(keycloakUserId, nameof(keycloakUserId), out var error))
        {
            return McpProtoHelper.FormatError(error);
        }

        try
        {
            var response = await client.GetEmployeeByKeycloakUserIdAsync(
                new GetEmployeeByKeycloakUserIdRequest { KeycloakUserId = StaffToolInput.ToGuid(keycloakUserId) },
                cancellationToken: cancellationToken);

            return StaffToolOutput.Json(StaffMapper.MapEmployee(response));
        }
        catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound)
        {
            return McpProtoHelper.FormatError("no employee for keycloak user");
        }
    }
}
