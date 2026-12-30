using DKH.CustomsService.Contracts.NationalHsCode.Api.Crud.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class GetNationalHsCodeByFullCodeTool
{
    [McpServerTool(Name = "get_national_hs_code_by_full_code"), Description("Get a national HS code row by system code and full code.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        NationalHsCodeCrudService.NationalHsCodeCrudServiceClient client,
        [Description("Nomenclature system code")] string systemCode,
        [Description("Full national HS code")] string fullCode,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (string.IsNullOrWhiteSpace(systemCode))
        {
            return McpProtoHelper.FormatError("systemCode is required");
        }

        if (string.IsNullOrWhiteSpace(fullCode))
        {
            return McpProtoHelper.FormatError("fullCode is required");
        }

        var model = await client.GetNationalHsCodeByFullCodeAsync(
            new GetNationalHsCodeByFullCodeRequest { SystemCode = systemCode, FullCode = fullCode },
            cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(CustomsMapper.MapNationalHsCode(model), McpJsonDefaults.Options);
    }
}
