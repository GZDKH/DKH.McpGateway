using DKH.CustomsService.Contracts.Customs.Api.Declarations.v1;
using DKH.CustomsService.Contracts.Customs.Models.v1;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class CreateCustomsDeclarationTool
{
    [McpServerTool(Name = "create_customs_declaration"), Description(
        "Create a customs declaration. itemsJson: JSON array [{\"hsCode\":\"0902\",\"description\":\"Tea\",\"quantity\":1,\"declaredValue\":10.0}].")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        DeclarationsService.DeclarationsServiceClient client,
        [Description("DeclarationType enum name")] string type,
        [Description("Destination country code")] string destinationCountry,
        [Description("ISO-4217 currency code")] string currency,
        [Description("Declaration item JSON array")] string itemsJson,
        [Description("Optional origin country code")] string? originCountry = null,
        [Description("Optional fulfillment ID")] string? fulfillmentId = null,
        [Description("Optional shipment ID")] string? shipmentId = null,
        [Description("Optional broker partner ID")] string? brokerPartnerId = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (!CustomsToolInput.TryParseEnum<DeclarationType>(type, out var parsedType))
        {
            return McpProtoHelper.FormatError("type is invalid");
        }

        if (string.IsNullOrWhiteSpace(destinationCountry))
        {
            return McpProtoHelper.FormatError("destinationCountry is required");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            return McpProtoHelper.FormatError("currency is required");
        }

        var request = new CreateDeclarationRequest
        {
            Type = parsedType,
            DestinationCountry = destinationCountry,
            OriginCountry = originCountry,
            Currency = currency,
            FulfillmentId = ToGuidValue(fulfillmentId),
            ShipmentId = ToGuidValue(shipmentId),
            BrokerPartnerId = ToGuidValue(brokerPartnerId),
        };

        var parseError = CustomsToolInput.PopulateDeclarationItems(request.Items, itemsJson);
        if (parseError is not null)
        {
            return McpProtoHelper.FormatError(parseError);
        }

        var declaration = await client.CreateDeclarationAsync(request, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(CustomsMapper.MapDeclaration(declaration), McpJsonDefaults.Options);
    }

    private static GuidValue? ToGuidValue(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : new GuidValue(value);
}
