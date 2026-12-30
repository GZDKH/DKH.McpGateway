using DKH.CustomsService.Contracts.WcoHsCode.Api.Crud.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class GetWcoHsHierarchyTool
{
    [McpServerTool(Name = "get_wco_hs_hierarchy"), Description("Get a WCO HS hierarchy by root code and HS revision.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        WcoHsCodeCrudService.WcoHsCodeCrudServiceClient client,
        [Description("Root WCO HS code")] string rootCode,
        [Description("HS revision")] string hsRevision,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (string.IsNullOrWhiteSpace(rootCode))
        {
            return McpProtoHelper.FormatError("rootCode is required");
        }

        if (string.IsNullOrWhiteSpace(hsRevision))
        {
            return McpProtoHelper.FormatError("hsRevision is required");
        }

        var response = await client.GetWcoHsHierarchyAsync(
            new GetWcoHsHierarchyRequest { RootCode = rootCode, HsRevision = hsRevision },
            cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(new { roots = response.Roots.Select(CustomsMapper.MapWcoHierarchyNode) }, McpJsonDefaults.Options);
    }
}
