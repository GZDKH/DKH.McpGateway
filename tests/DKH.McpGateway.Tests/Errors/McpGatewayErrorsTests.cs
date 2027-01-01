using System.Globalization;
using System.Net;
using System.Reflection;
using DKH.CounterpartyService.Contracts.Counterparty.Models.v1;
using DKH.EngagementService.Contracts.Engagement.Models.V1;
using DKH.McpGateway.Application;
using DKH.McpGateway.Application.Errors;
using DKH.McpGateway.Application.Tools.Common;
using DKH.Platform.Exceptions;
using Microsoft.Extensions.DependencyInjection;

namespace DKH.McpGateway.Tests.Errors;

public sealed class McpGatewayErrorsTests
{
    [Fact]
    public void MessageCatalog_CoversEveryDeclaredMessageKey_WithoutOrphans()
    {
        var keys = typeof(McpGatewayErrorMessageKeys)
            .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
            .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!)
            .ToArray();

        keys.Should().NotBeEmpty();
        McpGatewayErrorMessageCatalog.DefaultEnglishTemplates.Count.Should().Be(keys.Length);

        foreach (var key in keys)
        {
            McpGatewayErrorMessageCatalog.DefaultEnglishTemplates.Should().ContainKey(key);
            McpGatewayErrorMessageCatalog.DefaultEnglishTemplates[key].Should().NotBeNullOrWhiteSpace();
        }
    }

    [Fact]
    public void AddApplication_RegistersPlatformErrorMessageLocalizer()
    {
        var services = new ServiceCollection();

        services.AddApplication();

        using var provider = services.BuildServiceProvider();
        var localizer = provider.GetRequiredService<IPlatformErrorMessageLocalizer>();

        localizer.Should().BeSameAs(McpGatewayErrorMessageCatalog.Localizer);
        localizer.TryLocalize(
                McpGatewayErrorMessageKeys.PublicEndpointHttpsRequired,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["configKey"] = "Mcp:PublicEndpoint" },
                CultureInfo.InvariantCulture)
            .Should().Be("Mcp:PublicEndpoint must use HTTPS outside loopback development.");
    }

    [Fact]
    public void PlatformExceptionMapper_PreservesCanonicalCodesStatusAndMessages()
    {
        var mapper = new PlatformExceptionMapper(null, McpGatewayErrorMessageCatalog.Localizer);

        var invalidUrl = mapper.Map(McpGatewayErrors.PublicEndpointInvalidUrl("Mcp:PublicEndpoint"));
        invalidUrl.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        invalidUrl.ErrorCode.Should().Be(McpGatewayErrorCodes.PublicEndpointInvalidUrl);
        invalidUrl.MessageKey.Should().Be(McpGatewayErrorMessageKeys.PublicEndpointInvalidUrl);
        invalidUrl.Message.Should().Be("Mcp:PublicEndpoint must be an absolute HTTP(S) URL without user info, query, or fragment.");

        var invalidPath = mapper.Map(McpGatewayErrors.PublicEndpointInvalidPath("Mcp:PublicEndpoint", "/mcp"));
        invalidPath.ErrorCode.Should().Be(McpGatewayErrorCodes.PublicEndpointInvalidPath);
        invalidPath.MessageKey.Should().Be(McpGatewayErrorMessageKeys.PublicEndpointInvalidPath);
        invalidPath.Message.Should().Be("Mcp:PublicEndpoint must end with the exact canonical path /mcp without a trailing slash.");

        var httpsRequired = mapper.Map(McpGatewayErrors.PublicEndpointHttpsRequired("Mcp:PublicEndpoint"));
        httpsRequired.ErrorCode.Should().Be(McpGatewayErrorCodes.PublicEndpointHttpsRequired);
        httpsRequired.MessageKey.Should().Be(McpGatewayErrorMessageKeys.PublicEndpointHttpsRequired);

        var keycloakRequired = mapper.Map(McpGatewayErrors.KeycloakConfigRequired("Platform:Auth:Keycloak"));
        keycloakRequired.ErrorCode.Should().Be(McpGatewayErrorCodes.KeycloakConfigRequired);
        keycloakRequired.MessageKey.Should().Be(McpGatewayErrorMessageKeys.KeycloakConfigRequired);
        keycloakRequired.Message.Should().Be("Platform:Auth:Keycloak must define AuthServerUrl and Realm for MCP OAuth metadata.");

        var keycloakInvalid = mapper.Map(McpGatewayErrors.KeycloakExternalAuthUrlInvalid("Platform:Auth:Keycloak"));
        keycloakInvalid.ErrorCode.Should().Be(McpGatewayErrorCodes.KeycloakExternalAuthUrlInvalid);
        keycloakInvalid.MessageKey.Should().Be(McpGatewayErrorMessageKeys.KeycloakExternalAuthUrlInvalid);

        var keycloakHttps = mapper.Map(McpGatewayErrors.KeycloakExternalAuthHttpsRequired("Platform:Auth:Keycloak"));
        keycloakHttps.ErrorCode.Should().Be(McpGatewayErrorCodes.KeycloakExternalAuthHttpsRequired);
        keycloakHttps.MessageKey.Should().Be(McpGatewayErrorMessageKeys.KeycloakExternalAuthHttpsRequired);
    }

    [Fact]
    public void McpToolInput_ParsesExactNormalizedPrefixedAndInvalidEnums()
    {
        McpToolInput.TryParseEnum<TransportMode>("Air", out var exact).Should().BeTrue();
        exact.Should().Be(TransportMode.Air);

        McpToolInput.TryParseEnum<TransportMode>("TRANSPORT_MODE_SEA", out var prefixed).Should().BeTrue();
        prefixed.Should().Be(TransportMode.Sea);

        McpToolInput.TryParseEnum<FormFieldType>("multi_select", out var snakeCase).Should().BeTrue();
        snakeCase.Should().Be(FormFieldType.MultiSelect);

        McpToolInput.TryParseEnum<FormFieldType>("   ", out var blank).Should().BeFalse();
        blank.Should().Be(FormFieldType.Unspecified);

        McpToolInput.TryParseEnum<FormFieldType>("---", out var symbolsOnly).Should().BeFalse();
        symbolsOnly.Should().Be(FormFieldType.Unspecified);

        var requiredResult = McpToolInput.ParseRequiredEnum<FormFieldType>("Unspecified", "field.type", out var requiredError);
        requiredResult.Should().Be(FormFieldType.Unspecified);
        requiredError.Should().Be("field.type is invalid");

        var optionalResult = McpToolInput.ParseOptionalEnum<TransportMode>("bad_value", out var optionalError);
        optionalResult.Should().Be(TransportMode.Unspecified);
        optionalError.Should().Be("TransportMode value is invalid");

        McpToolInput.ToGuidOrNull("  ").Should().BeNull();
        McpToolInput.OptionalString("  hello  ").Should().Be("hello");
        McpToolInput.Required("", "name", out var missingError).Should().BeFalse();
        missingError.Should().Be("name is required");
    }
}
