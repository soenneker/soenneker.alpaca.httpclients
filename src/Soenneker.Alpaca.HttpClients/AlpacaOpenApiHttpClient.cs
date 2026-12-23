using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Dtos.HttpClientOptions;
using Soenneker.Alpaca.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.Alpaca.HttpClients;

public sealed class AlpacaOpenApiHttpClient : IAlpacaOpenApiHttpClient
{
    private readonly IHttpClientCache _httpClientCache;
    private readonly IConfiguration _config;

    private const string _prodBaseUrl = "https://paper-api.alpaca.markets";

    public AlpacaOpenApiHttpClient(IHttpClientCache httpClientCache, IConfiguration config)
    {
        _httpClientCache = httpClientCache;
        _config = config;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        return _httpClientCache.Get(nameof(AlpacaOpenApiHttpClient), (config: _config, baseUrl: _config["Alpaca:BaseUrls:Trading"] ?? _prodBaseUrl), static state =>
        {
            var endpoint = new Uri(state.baseUrl);
            return new HttpClientOptions
            {
                BaseAddress = endpoint,
                DelegatingHandlerFactories = [() => new AlpacaRoutingHandler(state.config)]
            };
        }, cancellationToken);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(nameof(AlpacaOpenApiHttpClient));
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(nameof(AlpacaOpenApiHttpClient));
    }
}
