using DKH.CustomsService.Contracts.NomenclatureSystem.Api.Crud.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class GetNomenclatureSystemByCodeTool
{
    [McpServerTool(Name = "get_nomenclature_system_by_code"), Description("Get a nomenclature system by code.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        NomenclatureSystemCrudService.NomenclatureSystemCrudServiceClient client,
        [Description("Nomenclature system code")] string code,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        if (string.IsNullOrWhiteSpace(code))
        {
            return McpProtoHelper.FormatError("code is required");
        }

        var system = await client.GetNomenclatureSystemByCodeAsync(
            new GetNomenclatureSystemByCodeRequest { Code = code },
            cancellationToken: cancellationToken);

        return JsonSerializer.Serialize(CustomsMapper.MapNomenclatureSystem(system), McpJsonDefaults.Options);
    }
}
