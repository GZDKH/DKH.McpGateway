using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;
using DKH.CounterpartyService.Contracts.Counterparty.Models.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class AttachCounterpartyDocumentTool
{
    [McpServerTool(Name = "attach_counterparty_document"), Description("Attach a verification/compliance document to a counterparty.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Counterparty ID")] string counterpartyId,
        [Description("CounterpartyDocumentKind")] string kind,
        [Description("Storage file reference")] string storageFileRef,
        [Description("Document number")] string number,
        [Description("Issued-at timestamp (ISO-8601, optional)")] string? issuedAt = null,
        [Description("Valid-until timestamp (ISO-8601, optional)")] string? validUntil = null,
        [Description("Issuing authority (optional)")] string? issuingAuthority = null,
        [Description("Notes text or JSON locale map (optional)")] string? notes = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (!CounterpartyToolInput.TryParseEnum<CounterpartyDocumentKind>(kind, out var documentKind))
        {
            return McpProtoHelper.FormatError("kind is invalid");
        }

        var request = new AttachCounterpartyDocumentRequest
        {
            CounterpartyId = CounterpartyToolInput.ToGuid(counterpartyId),
            Kind = documentKind,
            StorageFileRef = storageFileRef,
            Number = number,
            IssuedAt = CounterpartyToolInput.ParseTimestamp(issuedAt),
            ValidUntil = CounterpartyToolInput.ParseTimestamp(validUntil),
            IssuingAuthority = CounterpartyToolInput.OptionalString(issuingAuthority),
            Notes = CounterpartyToolInput.ParseLocalizedText(notes, nameof(notes), required: false, out var error),
        };
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.AttachCounterpartyDocumentAsync(request, cancellationToken: cancellationToken);
        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapDocument(response));
    }
}
