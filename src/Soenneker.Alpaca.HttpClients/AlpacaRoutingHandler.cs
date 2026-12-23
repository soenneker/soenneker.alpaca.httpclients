using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Extensions.Configuration;

namespace Soenneker.Alpaca.HttpClients;

internal sealed class AlpacaRoutingHandler(IConfiguration configuration) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Uri uri = request.RequestUri ?? throw new InvalidOperationException("Missing Alpaca URI.");
        string[] segments = uri.AbsolutePath.Split('/', 3);
        if (segments.Length != 3)
            throw new InvalidOperationException("Missing Alpaca API prefix.");

        string service = segments[1];
        string endpoint = service switch
        {
            "trading" => configuration["Alpaca:BaseUrls:Trading"] ?? "https://paper-api.alpaca.markets",
            "broker" => configuration["Alpaca:BaseUrls:Broker"] ?? "https://broker-api.sandbox.alpaca.markets",
            "market-data" when uri.Host.StartsWith("stream.", StringComparison.OrdinalIgnoreCase) =>
                configuration["Alpaca:BaseUrls:Stream"] ?? "https://stream.data.alpaca.markets",
            "market-data" => configuration["Alpaca:BaseUrls:MarketData"] ?? "https://data.alpaca.markets",
            _ => throw new InvalidOperationException($"Unknown Alpaca API prefix '{service}'.")
        };

        var target = new UriBuilder(endpoint);
        target.Path = target.Path.TrimEnd('/') + "/" + segments[2];
        target.Query = uri.Query;
        request.RequestUri = target.Uri;

        if (service == "broker")
        {
            string key = configuration.GetStringStrict("Alpaca:Broker:ApiKey");
            string secret = configuration.GetStringStrict("Alpaca:Broker:SecretKey");
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{key}:{secret}")));
        }
        else
        {
            request.Headers.Add("APCA-API-KEY-ID", configuration.GetStringStrict("Alpaca:ApiKey"));
            request.Headers.Add("APCA-API-SECRET-KEY", configuration.GetStringStrict("Alpaca:SecretKey"));
        }

        return base.SendAsync(request, cancellationToken);
    }
}
