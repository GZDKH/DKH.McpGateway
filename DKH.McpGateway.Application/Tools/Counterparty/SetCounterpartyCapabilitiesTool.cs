using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class SetCounterpartyCapabilitiesTool
{
    [McpServerTool(Name = "set_counterparty_capabilities"), Description(
        "Replace or clear logistics/service capabilities for a counterparty. Empty capabilitiesJson clears them.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        [Description("Capabilities JSON object; omit/empty to clear")] string? capabilitiesJson = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        var request = new SetCounterpartyCapabilitiesRequest
        {
            Id = CounterpartyToolInput.ToGuid(counterpartyId),
            Capabilities = CounterpartyToolInput.ParseCapabilities(capabilitiesJson, out var error),
        };
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.SetCounterpartyCapabilitiesAsync(request, cancellationToken: cancellationToken);
        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapCounterparty(response));
    }
}
