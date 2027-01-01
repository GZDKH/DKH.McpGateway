using DKH.McpGateway.Application.Errors;
using DKH.Platform.Authentication.Keycloak;
using Microsoft.AspNetCore.Authentication;
using ModelContextProtocol.AspNetCore.Authentication;
using ModelContextProtocol.Authentication;

namespace DKH.McpGateway.Api;

internal static class McpOAuthAuthentication
{
    internal const string ToolsScope = "mcp:tools";
    internal const string PublicEndpointKey = "Mcp:PublicEndpoint";

    internal static IServiceCollection AddMcpOAuthAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var authorizationServer = GetExternalAuthorizationServer(configuration);
        var publicEndpoint = GetPublicEndpoint(configuration);
        var resourceMetadataUri = GetResourceMetadataUri(publicEndpoint);

        services
            .AddAuthentication()
            .AddMcp(options =>
            {
                // One canonical resource prevents Host/scheme spoofing and keeps the
                // retained legacy SSE routes on the same OAuth audience as /mcp.
                options.ResourceMetadataUri = resourceMetadataUri;
                options.ResourceMetadata = new ProtectedResourceMetadata
                {
                    Resource = publicEndpoint.AbsoluteUri,
                    AuthorizationServers = [authorizationServer],
                    BearerMethodsSupported = ["header"],
                    // Keycloak uses this optional client scope to attach the canonical
                    // audience. Realm roles and API-key permissions remain the access gates.
                    ScopesSupported = [ToolsScope],
                    ResourceName = "DKH MCP Gateway"
                };
            });

        // JWT Bearer remains the default authenticate scheme (registered by
        // AddPlatformKeycloakAuth). MCP only owns challenges and RFC 9728 metadata.
        services.PostConfigure<AuthenticationOptions>(options =>
            options.DefaultChallengeScheme = McpAuthenticationDefaults.AuthenticationScheme);

        return services;
    }

    private static Uri GetPublicEndpoint(IConfiguration configuration)
    {
        var value = configuration[PublicEndpointKey];
        if (!TryParseAbsoluteHttpUri(value, out var endpoint))
        {
            throw McpGatewayErrors.PublicEndpointInvalidUrl(PublicEndpointKey);
        }

        if (!endpoint.AbsolutePath.Equals(McpGatewayEndpointRouting.HttpEndpoint, StringComparison.Ordinal) ||
            value!.EndsWith('/'))
        {
            throw McpGatewayErrors.PublicEndpointInvalidPath(PublicEndpointKey, McpGatewayEndpointRouting.HttpEndpoint);
        }

        if (endpoint.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
            !endpoint.IsLoopback)
        {
            throw McpGatewayErrors.PublicEndpointHttpsRequired(PublicEndpointKey);
        }

        return endpoint;
    }

    private static Uri GetResourceMetadataUri(Uri publicEndpoint)
    {
        var builder = new UriBuilder(
            publicEndpoint.Scheme,
            publicEndpoint.Host,
            publicEndpoint.IsDefaultPort ? -1 : publicEndpoint.Port,
            $"/.well-known/oauth-protected-resource{publicEndpoint.AbsolutePath}");
        return builder.Uri;
    }

    private static string GetExternalAuthorizationServer(IConfiguration configuration)
    {
        var keycloak = configuration.GetSection(PlatformKeycloakAuthOptions.Section);
        var baseUrl = keycloak[nameof(PlatformKeycloakAuthOptions.ExternalAuthServerUrl)];
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            baseUrl = keycloak[nameof(PlatformKeycloakAuthOptions.AuthServerUrl)];
        }

        var realm = keycloak[nameof(PlatformKeycloakAuthOptions.Realm)];
        if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(realm))
        {
            throw McpGatewayErrors.KeycloakConfigRequired(PlatformKeycloakAuthOptions.Section);
        }

        if (!TryParseAbsoluteHttpUri(baseUrl, out var parsedBaseUrl))
        {
            throw McpGatewayErrors.KeycloakExternalAuthUrlInvalid(PlatformKeycloakAuthOptions.Section);
        }

        if (parsedBaseUrl.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
            !parsedBaseUrl.IsLoopback)
        {
            throw McpGatewayErrors.KeycloakExternalAuthHttpsRequired(PlatformKeycloakAuthOptions.Section);
        }

        return $"{baseUrl.TrimEnd('/')}/realms/{Uri.EscapeDataString(realm)}";
    }

    private static bool TryParseAbsoluteHttpUri(string? value, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out Uri? uri)
    {
        uri = null;
        if (string.IsNullOrWhiteSpace(value) ||
            !Uri.TryCreate(value, UriKind.Absolute, out var parsed) ||
            (!parsed.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
             !parsed.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)) ||
            !string.IsNullOrEmpty(parsed.UserInfo) ||
            !string.IsNullOrEmpty(parsed.Query) ||
            !string.IsNullOrEmpty(parsed.Fragment))
        {
            return false;
        }

        uri = parsed;
        return true;
    }
}
