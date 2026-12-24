using System;
using System.Text.Json.Serialization;
using TMDbLib.Objects.General;

namespace TMDbLib.Objects.Movies;

/// <summary>
/// List entry containing a movie.
/// </summary>
public class ListResult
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
    /// Gets or sets the list description.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the favorite count.
    /// </summary>
    [JsonPropertyName("favorite_count")]
    public int FavoriteCount { get; set; }

    /// <summary>
    /// Gets or sets the list id.
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the language code, e.g. en.
    /// </summary>
    [JsonPropertyName("iso_639_1")]
    public string? Iso_639_1 { get; set; }

    /// <summary>
    /// Gets or sets the country code, e.g. US.
    /// </summary>
    [JsonPropertyName("iso_3166_1")]
    public string? Iso_3166_1 { get; set; }

    /// <summary>
    /// Gets or sets the item count.
    /// </summary>
    [JsonPropertyName("item_count")]
    public int ItemCount { get; set; }

    /// <summary>
    /// Gets or sets the list media type.
    /// </summary>
    [JsonPropertyName("list_type")]
    public MediaType ListType { get; set; }

    /// <summary>
    /// Gets or sets the list name.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the poster image path.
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
