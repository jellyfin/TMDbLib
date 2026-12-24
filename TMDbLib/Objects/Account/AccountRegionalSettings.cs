using System.Text.Json.Serialization;

namespace TMDbLib.Objects.Account;

/// <summary>
/// Represents the regional settings of a TMDb account.
/// </summary>
public class AccountRegionalSettings
{
    /// <summary>
    /// Gets or sets the country code, e.g. US.
    /// </summary>
    [JsonPropertyName("country")]
    public string? Country { get; set; }

    /// <summary>
    /// Gets or sets the fallback language, e.g. en-US.
    /// </summary>
    [JsonPropertyName("fallback_language")]
    public string? FallbackLanguage { get; set; }

    /// <summary>
    /// Gets or sets the language, e.g. en-US.
    /// </summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    /// <summary>
    /// Gets or sets the timezone, e.g. America/New_York.
    /// </summary>
    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }
}
