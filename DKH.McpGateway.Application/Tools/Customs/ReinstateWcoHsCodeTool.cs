using DKH.CustomsService.Contracts.WcoHsCode.Api.Crud.V2;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class ReinstateWcoHsCodeTool
{
    [McpServerTool(Name = "reinstate_wco_hs_code"), Description("Reinstate a retired WCO HS code row.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        WcoHsCodeCrudService.WcoHsCodeCrudServiceClient client,
        [Description("WCO HS code row ID")] string id,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        if (string.IsNullOrWhiteSpace(id))
        {
            return McpProtoHelper.FormatError("id is required");
        }

        await client.ReinstateWcoHsCodeAsync(new ReinstateWcoHsCodeRequest { Id = id }, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(new { ok = true, id }, McpJsonDefaults.Options);
    }
}
