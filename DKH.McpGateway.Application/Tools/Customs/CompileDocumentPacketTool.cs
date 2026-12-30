using DKH.CustomsService.Contracts.Customs.Api.DocumentPackets.v1;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class CompileDocumentPacketTool
{
    [McpServerTool(Name = "compile_document_packet"), Description("Compile a customs document packet.")]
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

        var packet = await client.CompilePacketAsync(
            new CompilePacketRequest { PacketId = packetId },
            cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(CustomsMapper.MapPacket(packet), McpJsonDefaults.Options);
    }
}
