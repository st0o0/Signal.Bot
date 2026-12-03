using System.Text.Json.Serialization;

namespace Signal.Bot.Types;

/// <summary>
/// Represents a member, administrator, pending invitation or join request of a Signal group as returned by the
/// expanded group endpoints. Members that are known only by their UUID have an empty <see cref="Number"/>.
/// </summary>
public record GroupMember
{
    /// <summary>
    /// Gets or sets the phone number of the member in international format; empty when the number is not known.
    /// </summary>
    [JsonPropertyName("number")]
    public string? Number { get; set; }

    /// <summary>
    /// Gets or sets the UUID of the member.
    /// </summary>
    [JsonPropertyName("uuid")]
    public string? Uuid { get; set; }
}
