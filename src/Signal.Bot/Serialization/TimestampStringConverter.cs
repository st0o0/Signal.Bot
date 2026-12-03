using System.Text.Json;

namespace Signal.Bot.Serialization;

/// <summary>
/// Writes a timestamp as a Unix epoch millisecond string, for the few signal-cli-rest-api fields
/// (the poll timestamps) that are declared as strings instead of int64.
/// </summary>
internal sealed class TimestampStringConverter : TimestampConverter
{
    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        var milliseconds = new DateTimeOffset(value).ToUnixTimeMilliseconds();
        writer.WriteStringValue(milliseconds.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }
}
