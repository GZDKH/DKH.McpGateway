using DKH.CustomsService.Contracts.NomenclatureSystem.Api.Crud.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class GetNomenclatureSystemTool
{
    [McpServerTool(Name = "get_nomenclature_system"), Description("Get a nomenclature system by ID.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        NomenclatureSystemCrudService.NomenclatureSystemCrudServiceClient client,
        [Description("Nomenclature system ID")] string id,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (string.IsNullOrWhiteSpace(id))
        {
            return McpProtoHelper.FormatError("id is required");
        }

        var system = await client.GetNomenclatureSystemAsync(new GetNomenclatureSystemRequest { Id = id }, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(CustomsMapper.MapNomenclatureSystem(system), McpJsonDefaults.Options);
    }
}
