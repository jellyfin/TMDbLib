using System.Text.Json.Serialization;
using TMDbLib.Objects.General.Schema;

namespace TMDbLib.Objects.Search
{
    /// <summary>
    /// Movie search result with a user rating.
    /// </summary>
    public class SearchMovieWithRating : SearchMovie
    {
        /// <summary>
        /// Gets or sets the TMDb object id of the rated item. This is not the numeric <see cref="TmdbEntity.Id"/>.
        /// </summary>
        [JsonPropertyName("media_id")]
        public string? MediaId { get; set; }

        /// <summary>
        /// Gets or sets the user rating.
        /// </summary>
        [JsonPropertyName("rating")]
        public double Rating { get; set; }
    }
}
