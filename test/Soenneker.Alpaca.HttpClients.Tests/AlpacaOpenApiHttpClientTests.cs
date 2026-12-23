using Soenneker.Alpaca.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Alpaca.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class AlpacaOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IAlpacaOpenApiHttpClient _httpclient;

    public AlpacaOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IAlpacaOpenApiHttpClient>(true);
    }

    [Test]
    public void Default()
    {

    }
}
