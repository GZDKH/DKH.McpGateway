using DKH.CustomsService.Contracts.Customs.Api.DocumentPackets.v1;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class CreateDocumentPacketTool
{
    [McpServerTool(Name = "create_document_packet"), Description("Create a customs document packet for a fulfillment/shipment.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        DocumentPacketsService.DocumentPacketsServiceClient client,
        [Description("Fulfillment ID")] string fulfillmentId,
        [Description("Optional shipment ID")] string? shipmentId = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(fulfillmentId))
        {
            return McpProtoHelper.FormatError("fulfillmentId is required");
        }

        var packet = await client.CreateDocumentPacketAsync(
            new CreateDocumentPacketRequest { FulfillmentId = fulfillmentId, ShipmentId = shipmentId },
            cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(CustomsMapper.MapPacket(packet), McpJsonDefaults.Options);
    }
}
