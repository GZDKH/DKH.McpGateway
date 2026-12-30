using DKH.CustomsService.Contracts.Customs.Api.Declarations.v1;
using DKH.CustomsService.Contracts.Customs.Models.v1;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class UpdateCustomsDeclarationStatusTool
{
    [McpServerTool(Name = "update_customs_declaration_status"), Description("Advance or reject a customs declaration status.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        DeclarationsService.DeclarationsServiceClient client,
        [Description("Customs declaration ID")] string declarationId,
        [Description("DeclarationStatus enum name")] string nextStatus,
        [Description("Required when nextStatus is Rejected")] string? reason = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(declarationId))
        {
            return McpProtoHelper.FormatError("declarationId is required");
        }

        if (!CustomsToolInput.TryParseEnum<DeclarationStatus>(nextStatus, out var parsedStatus))
        {
            return McpProtoHelper.FormatError("nextStatus is invalid");
        }

        if (parsedStatus == DeclarationStatus.Rejected && string.IsNullOrWhiteSpace(reason))
        {
            return McpProtoHelper.FormatError("reason is required when nextStatus is Rejected");
        }

        var declaration = await client.UpdateDeclarationStatusAsync(
            new UpdateDeclarationStatusRequest
            {
                DeclarationId = new GuidValue(declarationId),
                NextStatus = parsedStatus,
                Reason = reason,
            },
            cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(CustomsMapper.MapDeclaration(declaration), McpJsonDefaults.Options);
    }
}
