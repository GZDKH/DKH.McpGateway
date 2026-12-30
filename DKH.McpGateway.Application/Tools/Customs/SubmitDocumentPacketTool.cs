using DKH.CustomsService.Contracts.Customs.Api.DocumentPackets.v1;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class SubmitDocumentPacketTool
{
    [McpServerTool(Name = "submit_document_packet"), Description("Submit a customs document packet with an optional filing reference.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        DocumentPacketsService.DocumentPacketsServiceClient client,
        [Description("Document packet ID")] string packetId,
        [Description("Optional external filing reference")] string? filingReference = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(packetId))
        {
            return McpProtoHelper.FormatError("packetId is required");
        }

        var packet = await client.SubmitPacketAsync(
            new SubmitPacketRequest { PacketId = packetId, FilingReference = filingReference },
            cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(CustomsMapper.MapPacket(packet), McpJsonDefaults.Options);
    }
}
