using DKH.CustomsService.Contracts.Customs.Api.DocumentPackets.v1;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class GetDocumentPacketTool
{
    [McpServerTool(Name = "get_document_packet"), Description("Get a customs document packet by ID.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        DocumentPacketsService.DocumentPacketsServiceClient client,
        [Description("Document packet ID")] string packetId,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (string.IsNullOrWhiteSpace(packetId))
        {
            return McpProtoHelper.FormatError("packetId is required");
        }

        var packet = await client.GetDocumentPacketAsync(
            new GetDocumentPacketRequest { PacketId = packetId },
            cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(CustomsMapper.MapPacket(packet), McpJsonDefaults.Options);
    }
}
