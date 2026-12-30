using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class ArchiveCounterpartyTool
{
    [McpServerTool(Name = "archive_counterparty"), Description("Archive a counterparty by ID.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        [Description("Archive reason (optional)")] string? reason = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        await client.ArchiveCounterpartyAsync(
            new ArchiveCounterpartyRequest
            {
                Id = CounterpartyToolInput.ToGuid(counterpartyId),
                Reason = CounterpartyToolInput.OptionalString(reason),
            },
            cancellationToken: cancellationToken);

        return CounterpartyCrudToolOutput.Json(new { archived = true, counterpartyId });
    }
}
