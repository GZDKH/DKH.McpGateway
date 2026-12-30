using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;
using DKH.CounterpartyService.Contracts.Counterparty.Models.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class AttachCounterpartyMediaTool
{
    [McpServerTool(Name = "attach_counterparty_media"), Description("Attach a media reference to a counterparty.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        [Description("CounterpartyMediaKind")] string kind,
        [Description("Storage file reference")] string storageFileRef,
        [Description("Display order")] int displayOrder = 0,
        [Description("Whether this media is primary")] bool isPrimary = false,
        [Description("Alt text as text or JSON locale map (optional)")] string? altText = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (!CounterpartyToolInput.TryParseEnum<CounterpartyMediaKind>(kind, out var mediaKind))
        {
            return McpProtoHelper.FormatError("kind is invalid");
        }

        var request = new AttachCounterpartyMediaRequest
        {
            CounterpartyId = CounterpartyToolInput.ToGuid(counterpartyId),
            Kind = mediaKind,
            StorageFileRef = storageFileRef,
            DisplayOrder = displayOrder,
            IsPrimary = isPrimary,
            AltText = CounterpartyToolInput.ParseLocalizedText(altText, nameof(altText), required: false, out var error),
        };
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.AttachCounterpartyMediaAsync(request, cancellationToken: cancellationToken);
        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapMedia(response));
    }
}
