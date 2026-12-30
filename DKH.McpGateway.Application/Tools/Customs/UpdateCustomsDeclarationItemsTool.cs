using DKH.CustomsService.Contracts.Customs.Api.Declarations.v1;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class UpdateCustomsDeclarationItemsTool
{
    [McpServerTool(Name = "update_customs_declaration_items"), Description("Replace declaration items for a draft/amended declaration.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        DeclarationsService.DeclarationsServiceClient client,
        [Description("Customs declaration ID")] string declarationId,
        [Description("Declaration item JSON array")] string itemsJson,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(declarationId))
        {
            return McpProtoHelper.FormatError("declarationId is required");
        }

        var request = new UpdateDeclarationItemsRequest { DeclarationId = new GuidValue(declarationId) };
        var parseError = CustomsToolInput.PopulateDeclarationItems(request.Items, itemsJson);
        if (parseError is not null)
        {
            return McpProtoHelper.FormatError(parseError);
        }

        var declaration = await client.UpdateDeclarationItemsAsync(request, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(CustomsMapper.MapDeclaration(declaration), McpJsonDefaults.Options);
    }
}
