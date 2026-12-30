using DKH.CustomsService.Contracts.NationalHsCode.Api.Crud.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class ListNationalHsCodesTool
{
    [McpServerTool(Name = "list_national_hs_codes"), Description(
        "List national HS codes with optional systemCode, codePrefix, includeRetired, and asOfUtc filters.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        NationalHsCodeCrudService.NationalHsCodeCrudServiceClient client,
        [Description("Page number")] int page = 1,
        [Description("Page size")] int pageSize = 20,
        [Description("Optional nomenclature system code")] string? systemCode = null,
        [Description("Optional full-code prefix")] string? codePrefix = null,
        [Description("Include retired codes")] bool includeRetired = false,
        [Description("Optional ISO-8601 timestamp filter")] string? asOfUtc = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var request = new ListNationalHsCodesRequest
        {
            Page = page,
            PageSize = pageSize,
            SystemCode = systemCode ?? string.Empty,
            CodePrefix = codePrefix ?? string.Empty,
            IncludeRetired = includeRetired,
        };

        var parsedAsOf = CustomsToolInput.ParseTimestamp(asOfUtc);
        if (parsedAsOf is not null)
        {
            request.AsOfUtc = parsedAsOf;
        }

        var response = await client.ListNationalHsCodesAsync(request, cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(new
        {
            items = response.Items.Select(CustomsMapper.MapNationalHsCode),
            totalCount = response.TotalCount,
            page = response.Page,
            pageSize = response.PageSize,
        }, McpJsonDefaults.Options);
    }
}
