namespace DKH.McpGateway.Application.Errors;

/// <summary>
/// Canonical machine-readable error codes emitted by DKH.McpGateway.
/// </summary>
public static class McpGatewayErrorCodes
{
    public const string PublicEndpointInvalidUrl = "MCP_GATEWAY_PUBLIC_ENDPOINT_INVALID_URL";
    public const string PublicEndpointInvalidPath = "MCP_GATEWAY_PUBLIC_ENDPOINT_INVALID_PATH";
    public const string PublicEndpointHttpsRequired = "MCP_GATEWAY_PUBLIC_ENDPOINT_HTTPS_REQUIRED";
    public const string KeycloakConfigRequired = "MCP_GATEWAY_KEYCLOAK_CONFIG_REQUIRED";
    public const string KeycloakExternalAuthUrlInvalid = "MCP_GATEWAY_KEYCLOAK_EXTERNAL_AUTH_URL_INVALID";
    public const string KeycloakExternalAuthHttpsRequired = "MCP_GATEWAY_KEYCLOAK_EXTERNAL_AUTH_HTTPS_REQUIRED";
}
