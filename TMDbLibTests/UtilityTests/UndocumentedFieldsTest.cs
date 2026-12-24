using System;
using TMDbLib.Objects.Account;
using TMDbLib.Objects.Changes;
using TMDbLib.Objects.Credit;
using TMDbLib.Objects.Find;
using TMDbLib.Objects.General;
using TMDbLib.Objects.Lists;
using TMDbLib.Objects.Movies;
using TMDbLib.Objects.People;
using TMDbLib.Objects.Search;
using TMDbLib.Objects.TvShows;
using TMDbLib.Utilities.Serializer;
using Xunit;

namespace TMDbLibTests.UtilityTests;

/// <summary>
/// Contains tests for fields the API returns although they are missing from the TMDb OpenAPI spec.
/// The JSON is taken from actual responses, reduced to the relevant fields.
/// </summary>
public class UndocumentedFieldsTest
{
    /// <summary>
    /// Tests that the softcore flag is read for all media types carrying it.
    /// </summary>
    [Fact]
    public void TestSoftcore()
    {
        const string Json = """{"id":1,"softcore":true}""";

        Assert.True(Deserialize<Movie>(Json).Softcore);
        Assert.True(Deserialize<TvShow>(Json).Softcore);
        Assert.True(Deserialize<SearchMovie>(Json).Softcore);
        Assert.True(Deserialize<SearchTv>(Json).Softcore);
        Assert.True(Deserialize<CreditMedia>(Json).Softcore);
    }

    /// <summary>
    /// Tests that the flags of deleted items, for which TMDb returns null, can be read from the list of changes.
    /// </summary>
    [Fact]
    public void TestChangesListItem()
    {
        var existing = Deserialize<ChangesListItem>("""{"id":1,"adult":false,"softcore":false}""");
        var deleted = Deserialize<ChangesListItem>("""{"id":2,"adult":null,"softcore":null}""");

        Assert.False(existing.Softcore);
        Assert.Null(deleted.Softcore);
    }

    /// <summary>
    /// Tests that list metadata is read, including combined revenues exceeding the range of an integer.
    /// </summary>
    [Fact]
    public void TestListMetadata()
    {
        const string Json = """{"average_rating":6.7,"backdrop_path":"/kaIfm5ryEOwYg8mLbq8HkPuM1Fo.jpg","created_at":"2026-12-06T17:49:30Z","id":1,"public":true,"revenue":43124857678,"runtime":8433,"updated_at":"2026-03-31T23:42:01Z"}""";
        var updatedAt = new DateTime(2026, 3, 31, 23, 42, 1, DateTimeKind.Utc);

        var list = Deserialize<GenericList>(Json);
        Assert.Equal(6.7, list.AverageRating);
        Assert.Equal("/kaIfm5ryEOwYg8mLbq8HkPuM1Fo.jpg", list.BackdropPath);
        Assert.True(list.Public);
        Assert.Equal(43124857678, list.Revenue);
        Assert.Equal(8433, list.Runtime);
        Assert.Equal(updatedAt, list.UpdatedAt);

        var listResult = Deserialize<ListResult>(Json);
        Assert.Equal(6.7, listResult.AverageRating);
        Assert.Equal("/kaIfm5ryEOwYg8mLbq8HkPuM1Fo.jpg", listResult.BackdropPath);
        Assert.True(listResult.Public);
        Assert.Equal(43124857678, listResult.Revenue);
        Assert.Equal(8433, listResult.Runtime);
        Assert.Equal(updatedAt, listResult.UpdatedAt);

        Assert.Equal(new DateTime(2026, 12, 6, 17, 49, 30, DateTimeKind.Utc), Deserialize<AccountList>(Json).CreatedAt);
    }

    /// <summary>
    /// Tests that the profile and settings of an account are read.
    /// </summary>
    [Fact]
    public void TestAccountDetails()
    {
        var account = Deserialize<AccountDetails>("""
            {
                "accent_color": 8,
                "background_image": "",
                "content_settings": { "adult_content": false, "filter_profanity": true, "emoji_tone": null },
                "description": "",
                "id": 1,
                "regional_settings": { "language": "en-US", "fallback_language": "en-GB", "country": "BE", "timezone": "America/New_York" },
                "social_links": { "facebook_id": "a", "instagram_id": "b", "tiktok_id": "c", "twitter_id": "d", "youtube_id": "e" }
            }
            """);

        Assert.Equal(8, account.AccentColor);
        Assert.Equal(string.Empty, account.BackgroundImage);
        Assert.Equal(string.Empty, account.Description);

        Assert.NotNull(account.ContentSettings);
        Assert.False(account.ContentSettings.AdultContent);
        Assert.True(account.ContentSettings.FilterProfanity);

        Assert.NotNull(account.RegionalSettings);
        Assert.Equal("en-US", account.RegionalSettings.Language);
        Assert.Equal("en-GB", account.RegionalSettings.FallbackLanguage);
        Assert.Equal("BE", account.RegionalSettings.Country);
        Assert.Equal("America/New_York", account.RegionalSettings.Timezone);

        Assert.NotNull(account.SocialLinks);
        Assert.Equal("a", account.SocialLinks.FacebookId);
        Assert.Equal("b", account.SocialLinks.InstagramId);
        Assert.Equal("c", account.SocialLinks.TikTokId);
        Assert.Equal("d", account.SocialLinks.TwitterId);
        Assert.Equal("e", account.SocialLinks.YouTubeId);
    }

    /// <summary>
    /// Tests that the object id of rated items is read next to the numeric id.
    /// </summary>
    [Fact]
    public void TestRatedMediaId()
    {
        const string Json = """{"id":1396,"media_id":"54b78268c3a3686c68001d7b","rating":9}""";

        Assert.Equal("54b78268c3a3686c68001d7b", Deserialize<SearchMovieWithRating>(Json).MediaId);
        Assert.Equal("54b78268c3a3686c68001d7b", Deserialize<AccountSearchTv>(Json).MediaId);
    }

    /// <summary>
    /// Tests that all episode and season fields of a credit are read.
    /// </summary>
    [Fact]
    public void TestCreditEpisodesAndSeasons()
    {
        var media = Deserialize<CreditMedia>("""
            {
                "episodes": [{ "id": 62133, "vote_average": 9.7, "vote_count": 3, "media_type": "tv_episode", "episode_number": 4, "episode_type": "standard", "production_code": "x", "runtime": 5, "season_number": 0, "show_id": 1396 }],
                "seasons": [{ "id": 3572, "vote_average": 8.4, "media_type": "tv_season", "season_number": 1, "show_id": 1396 }]
            }
            """);

        var episode = Assert.Single(media.Episodes!);
        Assert.Equal(62133, episode.Id);
        Assert.Equal(9.7, episode.VoteAverage);
        Assert.Equal(3, episode.VoteCount);
        Assert.Equal(MediaType.TvEpisode, episode.MediaType);
        Assert.Equal("standard", episode.EpisodeType);
        Assert.Equal("x", episode.ProductionCode);
        Assert.Equal(5, episode.Runtime);
        Assert.Equal(1396, episode.ShowId);

        var season = Assert.Single(media.Seasons!);
        Assert.Equal(8.4, season.VoteAverage);
        Assert.Equal(MediaType.TvSeason, season.MediaType);
    }

    /// <summary>
    /// Tests that the remaining fields missing from the spec are read.
    /// </summary>
    [Fact]
    public void TestOtherFields()
    {
        var season = Deserialize<FindTvSeason>("""{"id":3572,"vote_average":8.4,"media_type":"tv_season"}""");
        Assert.Equal(8.4, season.VoteAverage);
        Assert.Equal(MediaType.TvSeason, season.MediaType);

        const string Credit = """{"id":1,"media_type":"tv","first_credit_air_date":"1987-11-10"}""";
        Assert.Equal(new DateTime(1987, 11, 10), Deserialize<CombinedCreditsCastTv>(Credit).FirstCreditAirDate);
        Assert.Equal(new DateTime(1987, 11, 10), Deserialize<CombinedCreditsCrewTv>(Credit).FirstCreditAirDate);

        Assert.Equal("Vince Gilligan", Deserialize<CreatedBy>("""{"id":66633,"original_name":"Vince Gilligan"}""").OriginalName);

        Assert.True(Deserialize<TranslationData>("""{"primary":true}""").Primary);
        Assert.Null(Deserialize<TranslationData>("""{"title":"Fight Club"}""").Primary);
    }

    /// <summary>
    /// Tests that the country of a tagged image survives the custom converter in both directions.
    /// </summary>
    [Fact]
    public void TestTaggedImageCountry()
    {
        var image = Deserialize<TaggedImage>("""{"iso_639_1":"en","iso_3166_1":"US","media_type":"movie"}""");
        Assert.Equal("US", image.Iso_3166_1);

        var roundTripped = Deserialize<TaggedImage>(TMDbJsonSerializer.Instance.SerializeToString(image));
        Assert.Equal("US", roundTripped.Iso_3166_1);
    }

    /// <summary>
    /// Tests that the value TMDb occasionally sends for the opposite side of an addition or deletion is read.
    /// </summary>
    [Fact]
    public void TestChangeItemOppositeValues()
    {
        var added = Assert.IsType<ChangeItemAdded>(Deserialize<ChangeItemBase>("""{"id":"6b22b4df30801f95ccc0c1db","action":"added","time":"2026-12-16 15:57:19 UTC","original_value":""}"""));
        Assert.Equal(string.Empty, added.OriginalValue);
        Assert.Null(added.Value);

        var deleted = Assert.IsType<ChangeItemDeleted>(Deserialize<ChangeItemBase>("""{"id":"6b1ba47c8a7d3938117490a2","action":"deleted","time":"2026-12-11 07:21:32 UTC","value":"","original_value":"x"}"""));
        Assert.Equal(string.Empty, deleted.Value);
        Assert.Equal("x", deleted.OriginalValue);
    }

    private static T Deserialize<T>(string json)
    {
        var result = TMDbJsonSerializer.Instance.DeserializeFromString<T>(json);
        Assert.NotNull(result);

        return result;
    }
}
