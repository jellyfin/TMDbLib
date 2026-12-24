using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace TMDbLib.Rest;

internal class RestResponse : IDisposable
{
    private readonly HttpResponseMessage? _response;

    public RestResponse(HttpResponseMessage? response)
    {
        _response = response;
    }

    public bool IsValid => _response is not null;

    public HttpStatusCode StatusCode => _response?.StatusCode ?? HttpStatusCode.NotFound;

    public async Task<Stream> GetContent()
    {
        if (_response is null)
        {
            throw new InvalidOperationException("Cannot get content from a null response");
        }

        return await _response.Content.ReadAsStreamAsync().ConfigureAwait(false);
    }

    public string? GetHeader(string name, string? @default = null)
    {
        // GetValues throws when the header is missing, so it can't be used to fall back to the default.
        if (_response is null || !_response.Headers.TryGetValues(name, out var values))
        {
            return @default;
        }

        return values.FirstOrDefault() ?? @default;
    }

    public virtual void Dispose()
    {
        _response?.Dispose();
    }
}
