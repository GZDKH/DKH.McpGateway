using DKH.CounterpartyService.Contracts.Counterparty.Services.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class GetCounterpartyFinancialDashboardTool
{
    [McpServerTool(Name = "get_counterparty_financial_dashboard"), Description("Get the financial dashboard projection for a counterparty.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyFinancialDashboardService.CounterpartyFinancialDashboardServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        [Description("Recent reconciliation act limit")] int reconciliationLimit = 10,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var response = await client.GetCounterpartyFinancialDashboardAsync(
            new GetCounterpartyFinancialDashboardRequest
            {
                CounterpartyId = CounterpartyToolInput.ToGuid(counterpartyId),
                ReconciliationLimit = Math.Max(reconciliationLimit, 0),
            },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapFinancialDashboard(response));
    }
}
