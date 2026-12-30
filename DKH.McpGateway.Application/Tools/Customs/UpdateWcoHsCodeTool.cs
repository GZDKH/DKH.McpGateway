using DKH.CustomsService.Contracts.WcoHsCode.Api.Crud.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class UpdateWcoHsCodeTool
{
    [McpServerTool(Name = "update_wco_hs_code"), Description("Update WCO HS code notes/translations.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        WcoHsCodeCrudService.WcoHsCodeCrudServiceClient client,
        [Description("WCO HS code row ID")] string id,
        [Description("Notes")] string? notes = null,
        [Description("Translations JSON array")] string? translationsJson = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(id))
        {
            return McpProtoHelper.FormatError("id is required");
        }

        var request = new UpdateWcoHsCodeRequest { Id = id, Notes = notes ?? string.Empty };
        var parseError = CustomsToolInput.PopulateWcoTranslations(request.Translations, translationsJson);
        if (parseError is not null)
        {
            return McpProtoHelper.FormatError(parseError);
        }

        var model = await client.UpdateWcoHsCodeAsync(request, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(CustomsMapper.MapWcoHsCode(model), McpJsonDefaults.Options);
    }
}
