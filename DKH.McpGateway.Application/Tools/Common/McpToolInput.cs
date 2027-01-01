using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;

namespace DKH.McpGateway.Application.Tools.Common;

/// <summary>
/// Shared input normalization and cached enum parsing helpers for MCP tool adapters.
/// </summary>
internal static class McpToolInput
{
    private const int StackAllocThreshold = 128;

    internal static GuidValue ToGuid(string value) => new(value.Trim());

    internal static GuidValue? ToGuidOrNull(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : new GuidValue(value.Trim());

    internal static string? OptionalString(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    internal static bool Required(string? value, string fieldName, [NotNullWhen(false)] out string? error)
    {
        error = string.IsNullOrWhiteSpace(value) ? $"{fieldName} is required" : null;
        return error is null;
    }

    internal static bool TryParseEnum<TEnum>(string? value, out TEnum parsed)
        where TEnum : struct, Enum
    {
        parsed = default;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var trimmed = value.AsSpan().Trim();
        if (Enum.TryParse(trimmed, ignoreCase: true, out parsed))
        {
            return true;
        }

        Span<char> buffer = trimmed.Length <= StackAllocThreshold
            ? stackalloc char[StackAllocThreshold]
            : new char[trimmed.Length];

        var normalizedLength = NormalizeEnumToken(trimmed, buffer);
        if (normalizedLength == 0)
        {
            return false;
        }

        var normalized = buffer[..normalizedLength];
        if (EnumLookup<TEnum>.TryGetExact(normalized, out parsed))
        {
            return true;
        }

        foreach (var entry in EnumLookup<TEnum>.Entries)
        {
            if (normalized.EndsWith(entry.NormalizedName.AsSpan(), StringComparison.Ordinal))
            {
                parsed = entry.Value;
                return true;
            }
        }

        return false;
    }

    internal static TEnum ParseOptionalEnum<TEnum>(string? value, out string? error)
        where TEnum : struct, Enum
    {
        error = null;
        if (string.IsNullOrWhiteSpace(value))
        {
            return default;
        }

        if (TryParseEnum<TEnum>(value, out var parsed))
        {
            return parsed;
        }

        error = $"{typeof(TEnum).Name} value is invalid";
        return default;
    }

    internal static TEnum ParseRequiredEnum<TEnum>(string? value, string fieldName, out string? error)
        where TEnum : struct, Enum
    {
        error = null;
        if (!TryParseEnum<TEnum>(value, out var parsed) || EqualityComparer<TEnum>.Default.Equals(parsed, default))
        {
            error = $"{fieldName} is invalid";
            return default;
        }

        return parsed;
    }

    private static int NormalizeEnumToken(ReadOnlySpan<char> value, Span<char> destination)
    {
        var written = 0;
        for (var i = 0; i < value.Length; i++)
        {
            var c = value[i];
            if (char.IsLetterOrDigit(c))
            {
                destination[written++] = char.ToUpperInvariant(c);
            }
        }

        return written;
    }

    private static string NormalizeEnumTokenToString(string value)
    {
        Span<char> buffer = value.Length <= StackAllocThreshold
            ? stackalloc char[StackAllocThreshold]
            : new char[value.Length];
        var written = NormalizeEnumToken(value.AsSpan(), buffer);
        return buffer[..written].ToString();
    }

    private static class EnumLookup<TEnum>
        where TEnum : struct, Enum
    {
        internal static readonly (string NormalizedName, TEnum Value)[] Entries = BuildEntries();
        private static readonly FrozenDictionary<string, TEnum> ExactByNormalizedName = BuildDictionary(Entries);
        private static readonly FrozenDictionary<string, TEnum>.AlternateLookup<ReadOnlySpan<char>> SpanLookup =
            ExactByNormalizedName.GetAlternateLookup<ReadOnlySpan<char>>();

        internal static bool TryGetExact(ReadOnlySpan<char> normalized, out TEnum value)
            => SpanLookup.TryGetValue(normalized, out value);

        private static (string NormalizedName, TEnum Value)[] BuildEntries()
        {
            var names = Enum.GetNames<TEnum>();
            var entries = new (string NormalizedName, TEnum Value)[names.Length];
            for (var i = 0; i < names.Length; i++)
            {
                entries[i] = (NormalizeEnumTokenToString(names[i]), Enum.Parse<TEnum>(names[i]));
            }

            return entries;
        }

        private static FrozenDictionary<string, TEnum> BuildDictionary((string NormalizedName, TEnum Value)[] entries)
        {
            var map = new Dictionary<string, TEnum>(entries.Length, StringComparer.Ordinal);
            foreach (var (normalizedName, value) in entries)
            {
                map.TryAdd(normalizedName, value);
            }

            return map.ToFrozenDictionary(StringComparer.Ordinal);
        }
    }
}
