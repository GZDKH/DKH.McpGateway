using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class RejectVerificationTool
{
    [McpServerTool(Name = "reject_verification"), Description("Reject a pending verification attempt.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Verification attempt ID")] string attemptId,
        [Description("Admin note or rejection reason (optional)")] string? note = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        var response = await client.RejectVerificationAsync(
            new RejectVerificationRequest
            {
                AttemptId = CounterpartyToolInput.ToGuid(attemptId),
                Note = CounterpartyToolInput.OptionalString(note),
            },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapVerificationAttempt(response));
    }
}
