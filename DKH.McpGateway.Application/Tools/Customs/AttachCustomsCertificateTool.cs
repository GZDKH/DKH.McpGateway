using DKH.CustomsService.Contracts.Customs.Api.Declarations.v1;
using DKH.CustomsService.Contracts.Customs.Models.v1;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class AttachCustomsCertificateTool
{
    [McpServerTool(Name = "attach_customs_certificate"), Description("Attach a certificate document reference to a customs declaration.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        DeclarationsService.DeclarationsServiceClient client,
        [Description("Customs declaration ID")] string declarationId,
        [Description("CertificateType enum name")] string type,
        [Description("Issuing authority")] string issuingAuthority,
        [Description("Document reference")] string documentRef,
        [Description("Optional ISO-8601 valid-from timestamp")] string? validFrom = null,
        [Description("Optional ISO-8601 valid-until timestamp")] string? validUntil = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(declarationId))
        {
            return McpProtoHelper.FormatError("declarationId is required");
        }

        if (!CustomsToolInput.TryParseEnum<CertificateType>(type, out var parsedType))
        {
            return McpProtoHelper.FormatError("type is invalid");
        }

        if (string.IsNullOrWhiteSpace(issuingAuthority))
        {
            return McpProtoHelper.FormatError("issuingAuthority is required");
        }

        if (string.IsNullOrWhiteSpace(documentRef))
        {
            return McpProtoHelper.FormatError("documentRef is required");
        }

        var request = new AttachCertificateRequest
        {
            DeclarationId = new GuidValue(declarationId),
            Type = parsedType,
            IssuingAuthority = issuingAuthority,
            DocumentRef = documentRef,
            ValidFrom = CustomsToolInput.ParseTimestamp(validFrom),
            ValidUntil = CustomsToolInput.ParseTimestamp(validUntil),
        };

        var declaration = await client.AttachCertificateAsync(request, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(CustomsMapper.MapDeclaration(declaration), McpJsonDefaults.Options);
    }
}
