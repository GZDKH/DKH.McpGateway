using DKH.CustomsService.Contracts.WcoHsCode.Api.Crud.V2;
using DKH.CustomsService.Contracts.WcoHsCode.Models.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class CreateWcoHsCodeTool
{
    [McpServerTool(Name = "create_wco_hs_code"), Description(
        "Create a WCO HS code row. translationsJson: JSON array [{\"lang\":\"en\",\"description\":\"Tea\",\"shortName\":\"Tea\"}].")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        WcoHsCodeCrudService.WcoHsCodeCrudServiceClient client,
        [Description("WCO HS code")] string code,
        [Description("HsCodeLevel enum name")] string level,
        [Description("HS revision")] string hsRevision,
        [Description("Optional parent WCO code")] string? parentCode = null,
        [Description("Notes")] string? notes = null,
        [Description("Translations JSON array")] string? translationsJson = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(code))
        {
            return McpProtoHelper.FormatError("code is required");
        }

        if (!CustomsToolInput.TryParseEnum<HsCodeLevel>(level, out var parsedLevel))
        {
            return McpProtoHelper.FormatError("level is invalid");
        }

        if (string.IsNullOrWhiteSpace(hsRevision))
        {
            return McpProtoHelper.FormatError("hsRevision is required");
        }

        var request = new CreateWcoHsCodeRequest
        {
            Code = code,
            Level = parsedLevel,
            ParentCode = parentCode ?? string.Empty,
            HsRevision = hsRevision,
            Notes = notes ?? string.Empty,
        };

        var parseError = CustomsToolInput.PopulateWcoTranslations(request.Translations, translationsJson);
        if (parseError is not null)
        {
            return McpProtoHelper.FormatError(parseError);
        }

        var model = await client.CreateWcoHsCodeAsync(request, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(CustomsMapper.MapWcoHsCode(model), McpJsonDefaults.Options);
    }
}
