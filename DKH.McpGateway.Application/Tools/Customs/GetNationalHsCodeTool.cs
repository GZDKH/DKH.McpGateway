using DKH.CustomsService.Contracts.NationalHsCode.Api.Crud.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class GetNationalHsCodeTool
{
    [McpServerTool(Name = "get_national_hs_code"), Description("Get a national HS code row by ID.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        NationalHsCodeCrudService.NationalHsCodeCrudServiceClient client,
        [Description("National HS code row ID")] string id,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (string.IsNullOrWhiteSpace(id))
        {
            return McpProtoHelper.FormatError("id is required");
        }

        var code = await client.GetNationalHsCodeAsync(new GetNationalHsCodeRequest { Id = id }, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(CustomsMapper.MapNationalHsCode(code), McpJsonDefaults.Options);
    }
}
