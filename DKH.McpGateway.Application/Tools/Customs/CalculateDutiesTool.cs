using DKH.CustomsService.Contracts.Duty.Api.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class CalculateDutiesTool
{
    [McpServerTool(Name = "calculate_duties"), Description("Calculate customs duties for HS lines.")]
    public static Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        DutyService.DutyServiceClient client,
        [Description("Destination country code")] string destinationCountry,
        [Description("Duty input lines JSON array")] string linesJson,
        [Description("Optional ISO-8601 timestamp filter")] string? asOfUtc = null,
        CancellationToken cancellationToken = default)
        => CalculateCustomsDutiesTool.ExecuteAsync(apiKeyContext, client, destinationCountry, linesJson, asOfUtc, cancellationToken);
}
