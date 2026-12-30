using DKH.CustomsService.Contracts.Customs.Api.DocumentPackets.v1;
using DKH.CustomsService.Contracts.Customs.Models.v1;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class AddDocumentPacketItemTool
{
    [McpServerTool(Name = "add_document_packet_item"), Description("Add a document reference to a customs document packet.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        DocumentPacketsService.DocumentPacketsServiceClient client,
        [Description("Document packet ID")] string packetId,
        [Description("DocumentPacketItemType enum name")] string itemType,
        [Description("Document reference")] string documentRef,
        [Description("Optional item description")] string? description = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(packetId))
        {
            return McpProtoHelper.FormatError("packetId is required");
        }

        if (!CustomsToolInput.TryParseEnum<DocumentPacketItemType>(itemType, out var parsedType))
        {
            return McpProtoHelper.FormatError("itemType is invalid");
        }

        if (string.IsNullOrWhiteSpace(documentRef))
        {
            return McpProtoHelper.FormatError("documentRef is required");
        }

        var packet = await client.AddItemAsync(
            new AddItemRequest
            {
                PacketId = packetId,
                ItemType = parsedType,
                DocumentRef = documentRef,
                Description = description,
            },
            cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(CustomsMapper.MapPacket(packet), McpJsonDefaults.Options);
    }
}
