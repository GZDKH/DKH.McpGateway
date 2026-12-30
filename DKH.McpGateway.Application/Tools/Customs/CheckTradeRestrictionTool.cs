using DKH.CustomsService.Contracts.Customs.Api.TradeRestrictions.v1;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class CheckTradeRestrictionTool
{
    [McpServerTool(Name = "check_trade_restriction"), Description("Check whether a route/HS code is restricted.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        TradeRestrictionsService.TradeRestrictionsServiceClient client,
        [Description("Destination country code")] string destinationCountry,
        [Description("HS code")] string hsCode,
        [Description("Optional origin country code")] string? originCountry = null,
        [Description("Optional ISO-8601 timestamp filter")] string? asOfUtc = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (string.IsNullOrWhiteSpace(destinationCountry))
        {
            return McpProtoHelper.FormatError("destinationCountry is required");
        }

        if (string.IsNullOrWhiteSpace(hsCode))
        {
            return McpProtoHelper.FormatError("hsCode is required");
        }

        var request = new CheckTradeRestrictionRequest
        {
            DestinationCountry = destinationCountry,
            OriginCountry = originCountry,
            HsCode = hsCode,
            AsOfUtc = CustomsToolInput.ParseTimestamp(asOfUtc),
        };

        var response = await client.CheckTradeRestrictionAsync(request, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(new
        {
            match = response.Match is null ? null : CustomsMapper.MapTradeRestriction(response.Match),
        }, McpJsonDefaults.Options);
    }
}
