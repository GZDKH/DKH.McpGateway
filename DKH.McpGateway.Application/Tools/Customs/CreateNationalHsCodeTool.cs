using DKH.CustomsService.Contracts.NationalHsCode.Api.Crud.V2;
using DKH.CustomsService.Contracts.WcoHsCode.Models.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class CreateNationalHsCodeTool
{
    [McpServerTool(Name = "create_national_hs_code"), Description(
        "Create a national HS code row. translationsJson: JSON array [{\"lang\":\"zh\",\"description\":\"Tea\",\"shortName\":\"Tea\"}].")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        NationalHsCodeCrudService.NationalHsCodeCrudServiceClient client,
        [Description("Nomenclature system code")] string systemCode,
        [Description("WCO base code")] string wcoCode,
        [Description("Extended national code suffix")] string extendedCode,
        [Description("HsCodeLevel enum name")] string level,
        [Description("Optional ISO-8601 valid-from timestamp")] string? validFrom = null,
        [Description("Optional ISO-8601 valid-until timestamp")] string? validUntil = null,
        [Description("Notes")] string? notes = null,
        [Description("Translations JSON array")] string? translationsJson = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(systemCode))
        {
            return McpProtoHelper.FormatError("systemCode is required");
        }

        if (string.IsNullOrWhiteSpace(wcoCode))
        {
            return McpProtoHelper.FormatError("wcoCode is required");
        }

        if (string.IsNullOrWhiteSpace(extendedCode))
        {
            return McpProtoHelper.FormatError("extendedCode is required");
        }

        if (!CustomsToolInput.TryParseEnum<HsCodeLevel>(level, out var parsedLevel))
        {
            return McpProtoHelper.FormatError("level is invalid");
        }

        var request = new CreateNationalHsCodeRequest
        {
            SystemCode = systemCode,
            WcoCode = wcoCode,
            ExtendedCode = extendedCode,
            Level = parsedLevel,
            ValidFrom = CustomsToolInput.ParseTimestamp(validFrom),
            ValidUntil = CustomsToolInput.ParseTimestamp(validUntil),
            Notes = notes ?? string.Empty,
        };

        var parseError = CustomsToolInput.PopulateNationalTranslations(request.Translations, translationsJson);
        if (parseError is not null)
        {
            return McpProtoHelper.FormatError(parseError);
        }

        var model = await client.CreateNationalHsCodeAsync(request, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(CustomsMapper.MapNationalHsCode(model), McpJsonDefaults.Options);
    }
}
