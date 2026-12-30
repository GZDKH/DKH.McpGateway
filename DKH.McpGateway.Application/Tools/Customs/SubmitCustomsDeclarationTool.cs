using DKH.CustomsService.Contracts.Customs.Api.Declarations.v1;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class SubmitCustomsDeclarationTool
{
    [McpServerTool(Name = "submit_customs_declaration"), Description("Submit a customs declaration with an optional filing reference.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        DeclarationsService.DeclarationsServiceClient client,
        [Description("Customs declaration ID")] string declarationId,
        [Description("Optional external filing reference")] string? filingReference = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(declarationId))
        {
            return McpProtoHelper.FormatError("declarationId is required");
        }

        var declaration = await client.SubmitDeclarationAsync(
            new SubmitDeclarationRequest { DeclarationId = new GuidValue(declarationId), FilingReference = filingReference },
            cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(CustomsMapper.MapDeclaration(declaration), McpJsonDefaults.Options);
    }
}
