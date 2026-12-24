using System.Text.Json.Serialization;

namespace TMDbLib.Objects.Account;

/// <summary>
/// Represents the content settings of a TMDb account.
/// </summary>
public class AccountContentSettings
{
    /// <summary>
    /// Gets or sets a value indicating whether adult content is shown.
    /// </summary>
    [JsonPropertyName("adult_content")]
    public bool AdultContent { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether profanity is filtered.
    /// </summary>
    [JsonPropertyName("filter_profanity")]
    public bool FilterProfanity { get; set; }
}
