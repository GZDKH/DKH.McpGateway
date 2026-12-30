namespace DKH.McpGateway.Application.Tools.Counterparty;

internal static class CounterpartyCrudToolOutput
{
    internal static string Json(object value) => JsonSerializer.Serialize(value, McpJsonDefaults.Options);
}
