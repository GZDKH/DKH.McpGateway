using DKH.StaffService.Contracts.Services.V1;
using StaffGrpc = DKH.StaffService.Contracts.Services.V1.Staff;

namespace DKH.McpGateway.Application.Tools.Staff;

[McpServerToolType]
public static class OpenCashierShiftTool
{
    [McpServerTool(Name = "open_cashier_shift"), Description("Open a cashier shift for an employee.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        StaffGrpc.StaffClient client,
        [Description("Employee ID")] string employeeId,
        [Description("Location context ID (optional)")] string? locationContextId = null,
        [Description("Location context name (optional)")] string? locationContextName = null,
        [Description("Register ID (optional)")] string? registerId = null,
        [Description("Terminal ID (optional)")] string? terminalId = null,
        [Description("Opening cash in minor units")] long openingCashMinor = 0,
        [Description("Currency code")] string? currencyCode = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (!StaffToolInput.Required(employeeId, nameof(employeeId), out var error))
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.OpenCashierShiftAsync(
            new OpenCashierShiftRequest
            {
                EmployeeId = StaffToolInput.ToGuid(employeeId),
                LocationContextId = StaffToolInput.OptionalString(locationContextId),
                LocationContextName = StaffToolInput.OptionalString(locationContextName),
                RegisterId = StaffToolInput.OptionalString(registerId),
                TerminalId = StaffToolInput.OptionalString(terminalId),
                OpeningCashMinor = openingCashMinor,
                CurrencyCode = StaffToolInput.OptionalString(currencyCode),
            },
            cancellationToken: cancellationToken);

        return StaffToolOutput.Json(StaffMapper.MapCashierShift(response));
    }
}
