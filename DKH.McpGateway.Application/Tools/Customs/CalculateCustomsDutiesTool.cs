using DKH.CustomsService.Contracts.Duty.Api.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class CalculateCustomsDutiesTool
{
    [McpServerTool(Name = "calculate_customs_duties"), Description(
        "Calculate customs duties for HS lines. " +
        "linesJson: JSON array [{\"hsCode\":\"0902\",\"systemCode\":\"CN\",\"origin\":\"JP\",\"quantity\":\"1\",\"declaredValue\":\"10.00\",\"valueCurrency\":\"USD\"}].")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        DutyService.DutyServiceClient client,
        [Description("Destination country code")] string destinationCountry,
        [Description("Duty input lines JSON array")] string linesJson,
        [Description("Optional ISO-8601 timestamp filter")] string? asOfUtc = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (string.IsNullOrWhiteSpace(destinationCountry))
        {
            return McpProtoHelper.FormatError("destinationCountry is required");
        }

        var request = new CalculateDutiesRequest { DestinationCountry = destinationCountry };

        var parsedAsOf = CustomsToolInput.ParseTimestamp(asOfUtc);
        if (parsedAsOf is not null)
        {
            request.AsOfUtc = parsedAsOf;
        }

        var parseError = CustomsToolInput.PopulateDutyLines(request.Lines, linesJson);
        if (parseError is not null)
        {
            return McpProtoHelper.FormatError(parseError);
        }

        var response = await client.CalculateDutiesAsync(request, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(CustomsMapper.MapDutyCalculation(response), McpJsonDefaults.Options);
    }
}
