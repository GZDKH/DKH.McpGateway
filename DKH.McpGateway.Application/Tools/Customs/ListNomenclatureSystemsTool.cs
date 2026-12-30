using DKH.CustomsService.Contracts.NomenclatureSystem.Api.Crud.V2;
using DKH.CustomsService.Contracts.NomenclatureSystem.Models.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class ListNomenclatureSystemsTool
{
    [McpServerTool(Name = "list_nomenclature_systems"), Description("List nomenclature systems with an optional region filter.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        NomenclatureSystemCrudService.NomenclatureSystemCrudServiceClient client,
        [Description("Page number")] int page = 1,
        [Description("Page size")] int pageSize = 20,
        [Description("Optional Region enum name")] string? region = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var response = await client.ListNomenclatureSystemsAsync(
            new ListNomenclatureSystemsRequest
            {
                Page = page,
                PageSize = pageSize,
                Region = CustomsToolInput.ParseEnumOrDefault<Region>(region),
            },
            cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(new
        {
            items = response.Items.Select(CustomsMapper.MapNomenclatureSystem),
            totalCount = response.TotalCount,
            page = response.Page,
            pageSize = response.PageSize,
        }, McpJsonDefaults.Options);
    }
}
