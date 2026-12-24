using System;
using System.Text.Json.Serialization;

namespace TMDbLib.Objects.Lists;

/// <summary>
/// Represents the base class for TMDb lists.
/// </summary>
public abstract class TMDbList
{
    /// <summary>
    /// Gets or sets the average rating of the items in the list.
    /// </summary>
    [JsonPropertyName("average_rating")]
    public double AverageRating { get; set; }

    /// <summary>
    /// Gets or sets the backdrop image path.
    /// </summary>
    [JsonPropertyName("backdrop_path")]
    public string? BackdropPath { get; set; }

    /// <summary>
    /// Gets or sets the description of the list.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the number of times the list has been favorited.
    /// </summary>
    [JsonPropertyName("favorite_count")]
    public int FavoriteCount { get; set; }

    /// <summary>
    /// Gets or sets the list ID.
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets a language code, e.g. en.
    /// </summary>
    [JsonPropertyName("iso_639_1")]
    public string? Iso_639_1 { get; set; }

    /// <summary>
    /// Gets or sets the number of items in the list.
    /// </summary>
    [JsonPropertyName("item_count")]
    public int ItemCount { get; set; }

    /// <summary>
    /// Gets or sets the name of the list.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the poster path for the list.
    /// </summary>
    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the list is public.
    /// </summary>
    [JsonPropertyName("public")]
    public bool Public { get; set; }

    /// <summary>
    /// Gets or sets the combined revenue of the items in the list.
    /// </summary>
    [JsonPropertyName("revenue")]
    public long Revenue { get; set; }

    /// <summary>
    /// Gets or sets the combined runtime of the items in the list, in minutes.
    /// </summary>
    [JsonPropertyName("runtime")]
    public int Runtime { get; set; }

    /// <summary>
    /// Gets or sets when the list was last updated.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public DateTime? UpdatedAt { get; set; }
}
