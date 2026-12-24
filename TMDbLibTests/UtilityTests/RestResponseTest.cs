using System.Net;
using System.Net.Http;
using TMDbLib.Rest;
using Xunit;

namespace TMDbLibTests.UtilityTests;

/// <summary>
/// Contains tests for the REST response wrapper.
/// </summary>
public class RestResponseTest
{
    /// <summary>
    /// Tests that the value of an existing header is returned instead of the default.
    /// </summary>
    [Fact]
    public void TestGetHeader()
    {
        using var message = new HttpResponseMessage(HttpStatusCode.OK);
        message.Headers.Add("Authentication-Callback", "https://www.themoviedb.org/authenticate/abc");
        using var response = new RestResponse(message);

        Assert.Equal("https://www.themoviedb.org/authenticate/abc", response.GetHeader("Authentication-Callback", "default"));
    }

    /// <summary>
    /// Tests that the default is returned for a missing header instead of throwing.
    /// </summary>
    [Fact]
    public void TestGetHeaderMissing()
    {
        using var message = new HttpResponseMessage(HttpStatusCode.OK);
        using var response = new RestResponse(message);

        Assert.Null(response.GetHeader("Authentication-Callback"));
        Assert.Equal("default", response.GetHeader("Authentication-Callback", "default"));
    }

    /// <summary>
    /// Tests that the default is returned when there is no response.
    /// </summary>
    [Fact]
    public void TestGetHeaderWithoutResponse()
    {
        using var response = new RestResponse(null);

        Assert.Null(response.GetHeader("Authentication-Callback"));
        Assert.Equal("default", response.GetHeader("Authentication-Callback", "default"));
    }
}
