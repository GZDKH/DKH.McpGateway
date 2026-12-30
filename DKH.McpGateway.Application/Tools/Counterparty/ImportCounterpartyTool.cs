using DKH.CounterpartyService.Contracts.Counterparty.Api.CounterpartyCrud.v1;

namespace DKH.McpGateway.Application.Tools.Counterparty;

[McpServerToolType]
public static class ImportCounterpartyTool
{
    [McpServerTool(Name = "import_counterparty"), Description(
        "Idempotently import a counterparty with caller-provided ID. Accepts PII inputs but never echoes them.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        CounterpartyCrudService.CounterpartyCrudServiceClient client,
        [Description("Counterparty ID to import")] string counterpartyId,
        [Description("CounterpartyKind")] string kind,
        [Description("Display name text or JSON locale map")] string displayName,
        [Description("Roles as JSON array or CSV (optional)")] string? roles = null,
        [Description("VerificationLevel (optional)")] string? verificationLevel = null,
        [Description("DataSource (optional)")] string? dataSource = null,
        [Description("VisibilityMode (optional)")] string? visibilityMode = null,
        [Description("Storefront scope IDs as JSON array or CSV (optional)")] string? storefrontScopeIds = null,
        [Description("Tags as JSON array or CSV (optional)")] string? tags = null,
        [Description("Description text or JSON locale map (optional)")] string? description = null,
        [Description("Parent counterparty ID (optional)")] string? parentCounterpartyId = null,
        [Description("Legal name PII input (optional; not echoed)")] string? legalName = null,
        [Description("Tax ID PII input (optional; not echoed)")] string? taxId = null,
        [Description("Registration number PII input (optional; not echoed)")] string? registrationNumber = null,
        [Description("Email PII input (optional; not echoed)")] string? email = null,
        [Description("Phone PII input (optional; not echoed)")] string? phone = null,
        [Description("Address JSON PII input (optional; not echoed)")] string? addressJson = null,
        [Description("Avatar attachment ID (optional)")] string? avatarAttachmentId = null,
        [Description("Document attachment IDs as JSON array or CSV (optional)")] string? documentAttachmentIds = null,
        CancellationToken cancellationToken = default)
    {
        apiKeyContext.EnsurePermission(McpPermissions.Write);

        var request = CounterpartyCrudToolRequests.Import(
            counterpartyId, kind, displayName, roles, verificationLevel, dataSource, visibilityMode, storefrontScopeIds,
            tags, description, parentCounterpartyId, legalName, taxId, registrationNumber, email, phone, addressJson,
            avatarAttachmentId, documentAttachmentIds, out var error);
        if (error is not null)
        {
            return McpProtoHelper.FormatError(error);
        }

        var response = await client.ImportCounterpartyAsync(request, cancellationToken: cancellationToken);
        return CounterpartyCrudToolOutput.Json(CounterpartyMapper.MapCounterparty(response));
    }
}
