using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TMDbLib.Client;
using TMDbLib.Objects.Movies;
using TMDbLib.Objects.TvShows;
using TMDbLibTests.Helpers;
using Xunit;

namespace TMDbLibTests;

/// <summary>
/// Contains tests for the query parameters sent to the API, without performing any actual requests.
/// </summary>
public class ClientRequestParameterTests
{
    /// <summary>
    /// Tests that the language and the video languages are both sent when requesting videos. TMDb only returns
    /// videos matching the language, so the video languages are needed to fall back to other languages.
    /// </summary>
    /// <param name="endpoint">The endpoint to request the videos from.</param>
    [Theory]
    [InlineData("movie")]
    [InlineData("show")]
    [InlineData("season")]
    [InlineData("episode")]
    public async Task TestVideosLanguageParametersAsync(string endpoint)
    {
        var query = await GetVideosQueryAsync(endpoint, "de-DE", "en,de");

        Assert.Contains("&language=de-DE&", query, StringComparison.Ordinal);
        Assert.Contains("&include_video_language=en%2Cde&", query, StringComparison.Ordinal);
        Assert.DoesNotContain("include_image_language", query, StringComparison.Ordinal);
    }

    /// <summary>
    /// Tests that no video languages are sent unless specified, and that the default image language is not used for videos.
    /// </summary>
    /// <param name="endpoint">The endpoint to request the videos from.</param>
    [Theory]
    [InlineData("movie")]
    [InlineData("show")]
    [InlineData("season")]
    [InlineData("episode")]
    public async Task TestVideosDefaultLanguageParametersAsync(string endpoint)
    {
        var query = await GetVideosQueryAsync(endpoint, null, null);

        Assert.Contains("&language=da&", query, StringComparison.Ordinal);
        Assert.DoesNotContain("include_video_language", query, StringComparison.Ordinal);
        Assert.DoesNotContain("include_image_language", query, StringComparison.Ordinal);
    }

    /// <summary>
    /// Tests that the default image language is used for TV shows, unless an image language is specified.
    /// </summary>
    /// <param name="includeImageLanguage">The image language to pass.</param>
    /// <param name="expected">The image language expected to be sent.</param>
    [Theory]
    [InlineData(null, "sv")]
    [InlineData("en", "en")]
    public async Task TestTvShowDefaultImageLanguageAsync(string? includeImageLanguage, string expected)
    {
        using var handler = new CapturingHandler();
        using var client = CreateClient(handler);

        await client.GetTvShowAsync(IdHelper.GameOfThrones, TvShowMethods.Images, includeImageLanguage: includeImageLanguage, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Contains($"&include_image_language={expected}&", handler.Query, StringComparison.Ordinal);
    }

    /// <summary>
    /// Tests that the video languages are sent when appending videos to a details request, but only if specified.
    /// </summary>
    /// <param name="endpoint">The endpoint to request the details from.</param>
    [Theory]
    [InlineData("movie")]
    [InlineData("show")]
    [InlineData("season")]
    [InlineData("episode")]
    public async Task TestDetailsVideoLanguageParametersAsync(string endpoint)
    {
        var query = await GetDetailsQueryAsync(endpoint, "en,de");

        Assert.Contains("&include_video_language=en%2Cde&", query, StringComparison.Ordinal);
        Assert.Contains("&include_image_language=sv&", query, StringComparison.Ordinal);
        Assert.Contains("&append_to_response=videos&", query, StringComparison.Ordinal);

        query = await GetDetailsQueryAsync(endpoint, null);

        Assert.DoesNotContain("include_video_language", query, StringComparison.Ordinal);
    }

    private static async Task<string> GetDetailsQueryAsync(string endpoint, string? includeVideoLanguage)
    {
        var token = TestContext.Current.CancellationToken;

        using var handler = new CapturingHandler();
        using var client = CreateClient(handler);

        _ = endpoint switch
        {
            "movie" => (object?)await client.GetMovieAsync(IdHelper.Avatar, null, null, MovieMethods.Videos, includeVideoLanguage, token),
            "show" => await client.GetTvShowAsync(IdHelper.GameOfThrones, TvShowMethods.Videos, includeVideoLanguage: includeVideoLanguage, cancellationToken: token),
            "season" => await client.GetTvSeasonAsync(IdHelper.GameOfThrones, 1, TvSeasonMethods.Videos, includeVideoLanguage: includeVideoLanguage, cancellationToken: token),
            "episode" => await client.GetTvEpisodeAsync(IdHelper.GameOfThrones, 1, 1, TvEpisodeMethods.Videos, includeVideoLanguage: includeVideoLanguage, cancellationToken: token),
            _ => throw new ArgumentOutOfRangeException(nameof(endpoint), endpoint, "Unknown endpoint")
        };

        return handler.Query;
    }

    private static async Task<string> GetVideosQueryAsync(string endpoint, string? language, string? includeVideoLanguage)
    {
        var token = TestContext.Current.CancellationToken;

        using var handler = new CapturingHandler();
        using var client = CreateClient(handler);

        _ = endpoint switch
        {
            "movie" => await client.GetMovieVideosAsync(IdHelper.Avatar, language, includeVideoLanguage, token),
            "show" => await client.GetTvShowVideosAsync(IdHelper.GameOfThrones, includeVideoLanguage, language, token),
            "season" => await client.GetTvSeasonVideosAsync(IdHelper.GameOfThrones, 1, language, includeVideoLanguage, token),
            "episode" => await client.GetTvEpisodeVideosAsync(IdHelper.GameOfThrones, 1, 1, language, includeVideoLanguage, token),
            _ => throw new ArgumentOutOfRangeException(nameof(endpoint), endpoint, "Unknown endpoint")
        };

        return handler.Query;
    }

    private static TMDbClient CreateClient(HttpMessageHandler handler)
    {
        return new TMDbClient(TestConfig.APIKey, true, "api.themoviedb.org", null, null, handler)
        {
            DefaultLanguage = "da",
            DefaultImageLanguage = "sv"
        };
    }

    /// <summary>
    /// Mock HTTP handler that captures the query string and returns an empty object.
    /// </summary>
    private class CapturingHandler : HttpMessageHandler
    {
        /// <summary>
        /// Gets the query string of the last request, delimited by ampersands on both ends.
        /// </summary>
        public string Query { get; private set; } = string.Empty;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Query = $"&{request.RequestUri!.Query.TrimStart('?')}&";

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json")
            });
        }
    }
}
