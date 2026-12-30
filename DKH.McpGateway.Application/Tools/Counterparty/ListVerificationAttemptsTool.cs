using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class ListVerificationAttemptsTool
{
    [McpServerTool(Name = "list_verification_attempts"), Description("List verification attempts for a counterparty.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var response = await client.ListVerificationAttemptsAsync(
            new ListVerificationAttemptsRequest { CounterpartyId = CounterpartyToolInput.ToGuid(counterpartyId) },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(new { attempts = response.Attempts.Select(CounterpartyMapper.MapVerificationAttempt) });
    }
}
