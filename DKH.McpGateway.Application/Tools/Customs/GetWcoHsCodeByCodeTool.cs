using DKH.CustomsService.Contracts.WcoHsCode.Api.Crud.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class GetWcoHsCodeByCodeTool
{
    [McpServerTool(Name = "get_wco_hs_code_by_code"), Description("Get a WCO HS code row by code and HS revision.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        WcoHsCodeCrudService.WcoHsCodeCrudServiceClient client,
        [Description("WCO HS code")] string code,
        [Description("HS revision")] string hsRevision,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (string.IsNullOrWhiteSpace(code))
        {
            return McpProtoHelper.FormatError("code is required");
        }

        if (string.IsNullOrWhiteSpace(hsRevision))
        {
            return McpProtoHelper.FormatError("hsRevision is required");
        }

        var model = await client.GetWcoHsCodeByCodeAsync(
            new GetWcoHsCodeByCodeRequest { Code = code, HsRevision = hsRevision },
            cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(CustomsMapper.MapWcoHsCode(model), McpJsonDefaults.Options);
    }
}
