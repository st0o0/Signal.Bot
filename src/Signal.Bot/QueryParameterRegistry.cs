using System.Globalization;
using System.Text;

namespace Signal.Bot;

/// <summary>
/// Default <see cref="IQueryParameterRegistry"/> that collects query parameters and renders them as an escaped query string.
/// </summary>
/// <remarks>
/// Values are formatted the way the signal-cli REST API expects them: booleans as <c>true</c>/<c>false</c>,
/// numbers and dates with the invariant culture, everything else with <see cref="object.ToString"/>.
/// Names and values are escaped with <see cref="Uri.EscapeDataString(string)"/>, so a <c>+</c> becomes <c>%2B</c>.
/// </remarks>
public sealed class QueryParameterRegistry : IQueryParameterRegistry
{
    private readonly StringBuilder _builder = new();

    /// <inheritdoc />
    public T AddAndGet<T>(string valueName, T value, Func<T, string>? valueFactory = null) where T : notnull
    {
        ArgumentNullException.ThrowIfNull(valueName);
        ArgumentNullException.ThrowIfNull(value);
        Add(valueName, value, valueFactory);
        return value;
    }

    /// <inheritdoc />
    public void Add<T>(string valueName, T value, Func<T, string>? valueFactory = null) where T : notnull
    {
        ArgumentNullException.ThrowIfNull(valueName);
        ArgumentNullException.ThrowIfNull(value);
        _builder
            .Append(_builder.Length == 0 ? '?' : '&')
            .Append(Uri.EscapeDataString(valueName))
            .Append('=')
            .Append(Uri.EscapeDataString(Format(value, valueFactory)));
    }

    /// <inheritdoc />
    public void AddRange<T>(string valueName, IEnumerable<T> values, Func<T, string>? valueFactory = null)
        where T : notnull
    {
        ArgumentNullException.ThrowIfNull(valueName);
        ArgumentNullException.ThrowIfNull(values);
        foreach (var value in values)
        {
            Add(valueName, value, valueFactory);
        }
    }

    /// <inheritdoc />
    public string Build() => _builder.ToString();

    private static string Format<T>(T value, Func<T, string>? valueFactory) where T : notnull
    {
        if (valueFactory is not null)
        {
            return valueFactory(value);
        }

        return value switch
        {
            bool flag => flag ? "true" : "false",
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString() ?? string.Empty
        };
    }
}
