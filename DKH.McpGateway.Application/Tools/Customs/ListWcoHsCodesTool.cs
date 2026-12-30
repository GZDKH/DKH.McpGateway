using DKH.CustomsService.Contracts.WcoHsCode.Api.Crud.V2;
using DKH.CustomsService.Contracts.WcoHsCode.Models.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class ListWcoHsCodesTool
{
    [McpServerTool(Name = "list_wco_hs_codes"), Description(
        "List WCO HS codes with optional level, codePrefix, hsRevision, and includeRetired filters.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        WcoHsCodeCrudService.WcoHsCodeCrudServiceClient client,
        [Description("Page number")] int page = 1,
        [Description("Page size")] int pageSize = 20,
        [Description("Optional HsCodeLevel enum name")] string? level = null,
        [Description("Optional code prefix")] string? codePrefix = null,
        [Description("Optional HS revision")] string? hsRevision = null,
        [Description("Include retired codes")] bool includeRetired = false,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var response = await client.ListWcoHsCodesAsync(
            new ListWcoHsCodesRequest
            {
                Page = page,
                PageSize = pageSize,
                Level = CustomsToolInput.ParseEnumOrDefault<HsCodeLevel>(level),
                CodePrefix = codePrefix ?? string.Empty,
                HsRevision = hsRevision ?? string.Empty,
                IncludeRetired = includeRetired,
            },
            cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(new
        {
            items = response.Items.Select(CustomsMapper.MapWcoHsCode),
            totalCount = response.TotalCount,
            page = response.Page,
            pageSize = response.PageSize,
        }, McpJsonDefaults.Options);
    }
}
