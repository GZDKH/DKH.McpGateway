namespace DKH.McpGateway.Application.Tools.Staff;

internal static class StaffToolOutput
{
    internal static string Json(object value) => JsonSerializer.Serialize(value, McpJsonDefaults.Options);
}
