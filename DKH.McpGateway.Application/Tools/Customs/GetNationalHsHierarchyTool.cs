using DKH.CustomsService.Contracts.NationalHsCode.Api.Crud.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class GetNationalHsHierarchyTool
{
    [McpServerTool(Name = "get_national_hs_hierarchy"), Description("Get a national HS hierarchy by system code and root code.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        NationalHsCodeCrudService.NationalHsCodeCrudServiceClient client,
        [Description("Nomenclature system code")] string systemCode,
        [Description("Root full code")] string rootCode,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (string.IsNullOrWhiteSpace(systemCode))
        {
            return McpProtoHelper.FormatError("systemCode is required");
        }

        if (string.IsNullOrWhiteSpace(rootCode))
        {
            return McpProtoHelper.FormatError("rootCode is required");
        }

        var response = await client.GetNationalHsHierarchyAsync(
            new GetNationalHsHierarchyRequest { SystemCode = systemCode, RootCode = rootCode },
            cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(new { roots = response.Roots.Select(CustomsMapper.MapNationalHierarchyNode) }, McpJsonDefaults.Options);
    }
}
