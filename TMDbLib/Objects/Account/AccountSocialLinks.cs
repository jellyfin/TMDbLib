using System.Text.Json.Serialization;

namespace TMDbLib.Objects.Account;

/// <summary>
/// Represents the social media accounts linked on a TMDb profile.
/// </summary>
public class AccountSocialLinks
{
    /// <summary>
    /// Gets or sets the Facebook id.
    /// </summary>
    [JsonPropertyName("facebook_id")]
    public string? FacebookId { get; set; }

    /// <summary>
    /// Gets or sets the Instagram id.
    /// </summary>
    [JsonPropertyName("instagram_id")]
    public string? InstagramId { get; set; }

    /// <summary>
    /// Gets or sets the TikTok id.
    /// </summary>
    [JsonPropertyName("tiktok_id")]
    public string? TikTokId { get; set; }

    /// <summary>
    /// Gets or sets the Twitter id.
    /// </summary>
    [JsonPropertyName("twitter_id")]
    public string? TwitterId { get; set; }

    /// <summary>
    /// Gets or sets the YouTube id.
    /// </summary>
    [JsonPropertyName("youtube_id")]
    public string? YouTubeId { get; set; }
}
