using DKH.CustomsService.Contracts.NomenclatureSystem.Api.Crud.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class UpdateNomenclatureSystemTool
{
    [McpServerTool(Name = "update_nomenclature_system"), Description("Update nomenclature system source/revision/countries/translations.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        NomenclatureSystemCrudService.NomenclatureSystemCrudServiceClient client,
        [Description("Nomenclature system ID")] string id,
        [Description("Source URL")] string? sourceUrl = null,
        [Description("Current revision")] string? currentRevision = null,
        [Description("ISO country code JSON array")] string? isoCountryCodesJson = null,
        [Description("Translations JSON array")] string? translationsJson = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(id))
        {
            return McpProtoHelper.FormatError("id is required");
        }

        var request = new UpdateNomenclatureSystemRequest
        {
            Id = id,
            SourceUrl = sourceUrl ?? string.Empty,
            CurrentRevision = currentRevision ?? string.Empty,
        };

        var countriesError = CustomsToolInput.PopulateIsoCountryCodes(request.IsoCountryCodes, isoCountryCodesJson);
        if (countriesError is not null)
        {
            return McpProtoHelper.FormatError(countriesError);
        }

        var translationsError = CustomsToolInput.PopulateNomenclatureTranslations(request.Translations, translationsJson);
        if (translationsError is not null)
        {
            return McpProtoHelper.FormatError(translationsError);
        }

        var model = await client.UpdateNomenclatureSystemAsync(request, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(CustomsMapper.MapNomenclatureSystem(model), McpJsonDefaults.Options);
    }
}
