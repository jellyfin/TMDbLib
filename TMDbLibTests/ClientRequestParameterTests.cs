using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TMDbLib.Client;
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
