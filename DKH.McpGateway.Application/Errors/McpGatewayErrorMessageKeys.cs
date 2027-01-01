namespace DKH.McpGateway.Application.Errors;

/// <summary>
/// Canonical localization message keys for DKH.McpGateway errors.
/// </summary>
public static class McpGatewayErrorMessageKeys
{
    public const string PublicEndpointInvalidUrl = "mcp_gateway.oauth.public_endpoint_invalid_url";
    public const string PublicEndpointInvalidPath = "mcp_gateway.oauth.public_endpoint_invalid_path";
    public const string PublicEndpointHttpsRequired = "mcp_gateway.oauth.public_endpoint_https_required";
    public const string KeycloakConfigRequired = "mcp_gateway.oauth.keycloak_config_required";
    public const string KeycloakExternalAuthUrlInvalid = "mcp_gateway.oauth.keycloak_external_auth_url_invalid";
    public const string KeycloakExternalAuthHttpsRequired = "mcp_gateway.oauth.keycloak_external_auth_https_required";
}
