using System;
using System.Text.Json.Serialization;
using TMDbLib.Objects.General;

namespace TMDbLib.Objects.Lists;

/// <summary>
/// Represents an account-specific list.
/// </summary>
public class AccountList : TMDbList
{
    /// <summary>
    /// Gets or sets when the list was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the media type of the list.
    /// </summary>
    [JsonPropertyName("list_type")]
    public MediaType ListType { get; set; }
}
