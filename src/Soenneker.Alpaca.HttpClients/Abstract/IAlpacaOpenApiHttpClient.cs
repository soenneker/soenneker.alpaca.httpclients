using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.Alpaca.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for Alpaca.
/// </summary>
public interface IAlpacaOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached Alpaca client.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
