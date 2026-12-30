using DKH.CustomsService.Contracts.NationalHsCode.Api.Crud.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class RetireNationalHsCodeTool
{
    [McpServerTool(Name = "retire_national_hs_code"), Description("Retire a national HS code row.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        NationalHsCodeCrudService.NationalHsCodeCrudServiceClient client,
        [Description("National HS code row ID")] string id,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(id))
        {
            return McpProtoHelper.FormatError("id is required");
        }

        await client.RetireNationalHsCodeAsync(new RetireNationalHsCodeRequest { Id = id }, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(new { ok = true, id }, McpJsonDefaults.Options);
    }
}
