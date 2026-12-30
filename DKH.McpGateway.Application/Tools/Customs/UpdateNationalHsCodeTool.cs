using DKH.CustomsService.Contracts.NationalHsCode.Api.Crud.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class UpdateNationalHsCodeTool
{
    [McpServerTool(Name = "update_national_hs_code"), Description("Update national HS code dates/notes/translations.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        NationalHsCodeCrudService.NationalHsCodeCrudServiceClient client,
        [Description("National HS code row ID")] string id,
        [Description("Optional ISO-8601 valid-from timestamp")] string? validFrom = null,
        [Description("Optional ISO-8601 valid-until timestamp")] string? validUntil = null,
        [Description("Notes")] string? notes = null,
        [Description("Translations JSON array")] string? translationsJson = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(id))
        {
            return McpProtoHelper.FormatError("id is required");
        }

        var request = new UpdateNationalHsCodeRequest
        {
            Id = id,
            ValidFrom = CustomsToolInput.ParseTimestamp(validFrom),
            ValidUntil = CustomsToolInput.ParseTimestamp(validUntil),
            Notes = notes ?? string.Empty,
        };

        var parseError = CustomsToolInput.PopulateNationalTranslations(request.Translations, translationsJson);
        if (parseError is not null)
        {
            return McpProtoHelper.FormatError(parseError);
        }

        var model = await client.UpdateNationalHsCodeAsync(request, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(CustomsMapper.MapNationalHsCode(model), McpJsonDefaults.Options);
    }
}
