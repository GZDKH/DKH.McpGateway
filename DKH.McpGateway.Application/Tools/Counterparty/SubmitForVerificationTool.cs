using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class SubmitForVerificationTool
{
    [McpServerTool(Name = "submit_for_verification"), Description("Submit a counterparty for the next verification level.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        [Description("Evidence document refs as JSON array or CSV (optional)")] string? documentMediaRefs = null,
        [Description("Submitter note (optional)")] string? note = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        var request = new SubmitForVerificationRequest
        {
            CounterpartyId = CounterpartyToolInput.ToGuid(counterpartyId),
            Note = CounterpartyToolInput.OptionalString(note),
        };
        request.DocumentMediaRefs.Add(CounterpartyToolInput.ParseStringList(documentMediaRefs, nameof(documentMediaRefs), out var error));
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.SubmitForVerificationAsync(request, cancellationToken: cancellationToken);
        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapVerificationAttempt(response));
    }
}
