using DKH.CustomsService.Contracts.Customs.Api.Declarations.v1;
using DKH.CustomsService.Contracts.Customs.Models.v1;

namespace DKH.McpGateway.Application.Tools.Customs;

[McpServerToolType]
public static class ListCustomsDeclarationsTool
{
    [McpServerTool(Name = "list_customs_declarations"), Description("List customs declarations with optional fulfillment, shipment, and status filters.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        DeclarationsService.DeclarationsServiceClient client,
        [Description("Page number")] int page = 1,
        [Description("Page size")] int pageSize = 20,
        [Description("Optional fulfillment ID")] string? fulfillmentId = null,
        [Description("Optional shipment ID")] string? shipmentId = null,
        [Description("Optional DeclarationStatus enum name")] string? status = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Read);

        var request = new ListDeclarationsRequest
        {
            Page = page,
            PageSize = pageSize,
            Status = CustomsToolInput.ParseEnumOrDefault<DeclarationStatus>(status),
        };
        if (!string.IsNullOrWhiteSpace(fulfillmentId))
        {
            request.FulfillmentId = new GuidValue(fulfillmentId);
        }

        if (!string.IsNullOrWhiteSpace(shipmentId))
        {
            request.ShipmentId = new GuidValue(shipmentId);
        }

        var response = await client.ListDeclarationsAsync(request, cancellationToken: cancellationToken);
        return JsonSerializer.Serialize(new
        {
            items = response.Items.Select(CustomsMapper.MapDeclaration),
            totalCount = response.TotalCount,
            page = response.Page,
            pageSize = response.PageSize,
        }, McpJsonDefaults.Options);
    }
}
