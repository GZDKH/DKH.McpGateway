using DKH.CustomsService.Contracts.Customs.Api.DocumentPackets.v1;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class AcknowledgeDocumentPacketTool
{
    [McpServerTool(Name = "acknowledge_document_packet"), Description("Mark a submitted customs document packet as acknowledged.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        DocumentPacketsService.DocumentPacketsServiceClient client,
        [Description("Document packet ID")] string packetId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(packetId))
        {
            return McpProtoHelper.FormatError("packetId is required");
        }

        var packet = await client.AcknowledgePacketAsync(
            new AcknowledgePacketRequest { PacketId = packetId },
            cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(CustomsMapper.MapPacket(packet), McpJsonDefaults.Options);
    }
}
