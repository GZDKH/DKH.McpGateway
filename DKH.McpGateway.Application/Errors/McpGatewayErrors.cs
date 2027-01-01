using System.Globalization;
using System.Net;
using DKH.Platform;

namespace DKH.McpGateway.Application.Errors;

/// <summary>
/// Factory methods creating typed McpGateway platform exceptions with canonical codes and message keys.
/// </summary>
public static class McpGatewayErrors
{
    public static PlatformException PublicEndpointInvalidUrl(string configKey)
        => Create(
            McpGatewayErrorCodes.PublicEndpointInvalidUrl,
            McpGatewayErrorMessageKeys.PublicEndpointInvalidUrl,
            HttpStatusCode.InternalServerError,
            Args("configKey", configKey));

    public static PlatformException PublicEndpointInvalidPath(string configKey, string canonicalPath)
        => Create(
            McpGatewayErrorCodes.PublicEndpointInvalidPath,
            McpGatewayErrorMessageKeys.PublicEndpointInvalidPath,
            HttpStatusCode.InternalServerError,
            Args("configKey", configKey, "canonicalPath", canonicalPath));

    public static PlatformException PublicEndpointHttpsRequired(string configKey)
        => Create(
            McpGatewayErrorCodes.PublicEndpointHttpsRequired,
            McpGatewayErrorMessageKeys.PublicEndpointHttpsRequired,
            HttpStatusCode.InternalServerError,
            Args("configKey", configKey));

    public static PlatformException KeycloakConfigRequired(string section)
        => Create(
            McpGatewayErrorCodes.KeycloakConfigRequired,
            McpGatewayErrorMessageKeys.KeycloakConfigRequired,
            HttpStatusCode.InternalServerError,
            Args("section", section));

    public static PlatformException KeycloakExternalAuthUrlInvalid(string section)
        => Create(
            McpGatewayErrorCodes.KeycloakExternalAuthUrlInvalid,
            McpGatewayErrorMessageKeys.KeycloakExternalAuthUrlInvalid,
            HttpStatusCode.InternalServerError,
            Args("section", section));

    public static PlatformException KeycloakExternalAuthHttpsRequired(string section)
        => Create(
            McpGatewayErrorCodes.KeycloakExternalAuthHttpsRequired,
            McpGatewayErrorMessageKeys.KeycloakExternalAuthHttpsRequired,
            HttpStatusCode.InternalServerError,
            Args("section", section));

    private static Dictionary<string, object?> Args(string key, object? value)
        => new(1, StringComparer.Ordinal) { [key] = value };

    private static Dictionary<string, object?> Args(string key1, object? value1, string key2, object? value2)
        => new(2, StringComparer.Ordinal) { [key1] = value1, [key2] = value2 };

    private static PlatformException Create(
        string errorCode,
        string messageKey,
        HttpStatusCode statusCode,
        IReadOnlyDictionary<string, object?>? messageArgs = null)
        => new(
            FormatFallback(messageKey, messageArgs),
            errorCode,
            statusCode,
            messageKey,
            messageArgs);

    private static string FormatFallback(
        string messageKey,
        IReadOnlyDictionary<string, object?>? messageArgs)
        => McpGatewayErrorMessageCatalog.Localizer.TryLocalize(messageKey, messageArgs, CultureInfo.InvariantCulture)
           ?? messageKey;
}
