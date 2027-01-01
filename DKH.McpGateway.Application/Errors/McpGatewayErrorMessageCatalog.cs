using System.Collections.Frozen;
using DKH.Platform.Exceptions;

namespace DKH.McpGateway.Application.Errors;

/// <summary>
/// Default English (en-US) error message templates for DKH.McpGateway.
/// </summary>
public static class McpGatewayErrorMessageCatalog
{
    private static readonly FrozenDictionary<string, string> EnglishTemplates =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [McpGatewayErrorMessageKeys.PublicEndpointInvalidUrl] =
                "{configKey} must be an absolute HTTP(S) URL without user info, query, or fragment.",
            [McpGatewayErrorMessageKeys.PublicEndpointInvalidPath] =
                "{configKey} must end with the exact canonical path {canonicalPath} without a trailing slash.",
            [McpGatewayErrorMessageKeys.PublicEndpointHttpsRequired] =
                "{configKey} must use HTTPS outside loopback development.",
            [McpGatewayErrorMessageKeys.KeycloakConfigRequired] =
                "{section} must define AuthServerUrl and Realm for MCP OAuth metadata.",
            [McpGatewayErrorMessageKeys.KeycloakExternalAuthUrlInvalid] =
                "{section}:ExternalAuthServerUrl must be an absolute HTTP(S) URL without user info, query, or fragment.",
            [McpGatewayErrorMessageKeys.KeycloakExternalAuthHttpsRequired] =
                "{section}:ExternalAuthServerUrl must use HTTPS outside loopback development.",
        }.ToFrozenDictionary(StringComparer.Ordinal);

    /// <summary>
    /// Gets the immutable default English template map.
    /// </summary>
    public static IReadOnlyDictionary<string, string> DefaultEnglishTemplates => EnglishTemplates;

    /// <summary>
    /// Gets the shared localizer instance backed by the default English templates.
    /// </summary>
    public static DefaultPlatformErrorMessageLocalizer Localizer { get; } = CreateLocalizer();

    /// <summary>
    /// Creates a new <see cref="DefaultPlatformErrorMessageLocalizer"/> populated with McpGateway templates.
    /// </summary>
    public static DefaultPlatformErrorMessageLocalizer CreateLocalizer() => new(EnglishTemplates);
}
