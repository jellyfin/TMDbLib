using System.Text.Json.Serialization;
using TMDbLib.Utilities.Converters;

namespace TMDbLib.Objects.Changes;

/// <summary>
/// Represents a change item for a deleted action.
/// </summary>
public class ChangeItemDeleted : ChangeItemBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ChangeItemDeleted"/> class.
    /// </summary>
    public ChangeItemDeleted()
    {
        Action = ChangeAction.Deleted;
    }

    /// <summary>
    /// Gets or sets the original value before deletion.
    /// </summary>
    [JsonPropertyName("original_value")]
    [JsonConverter(typeof(TmdbChangeValueConverter))]
    public object? OriginalValue { get; set; }

    /// <summary>
    /// Gets or sets the value after the deletion. TMDb usually omits this, and otherwise sends an empty value.
    /// </summary>
    [JsonPropertyName("value")]
    [JsonConverter(typeof(TmdbChangeValueConverter))]
    public object? Value { get; set; }
}
