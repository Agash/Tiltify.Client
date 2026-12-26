using System.Globalization;
using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Tiltify.Client.Abstractions;
using Tiltify.Client.Authentication;
using Tiltify.Client.DependencyInjection;

namespace Tiltify.Client.Tests.Api;

/// <summary>The client factory as an app composes it: AddTiltifyClient with the HTTP client's primary handler swapped.</summary>
[TestClass]
public sealed class TiltifyClientFactoryTests(TestContext testContext)
{
    private static readonly TiltifyCredentials _alpha = new("alpha", "alpha-secret");
    private static readonly TiltifyCredentials _beta = new("beta", "beta-secret");

    [TestMethod]
    public async Task CreateApiClient_AuthenticatesAsTheGivenCredentials()
    {
        using Composition app = new();

        _ = await app
            .Factory.CreateApiClient(_alpha)
            .Api.Public.Campaigns["camp-1"]
            .Polls.GetAsync(cancellationToken: testContext.CancellationToken);
        _ = await app
            .Factory.CreateApiClient(_beta)
            .Api.Public.Campaigns["camp-1"]
            .Polls.GetAsync(cancellationToken: testContext.CancellationToken);

        Assert.AreSequenceEqual(
            ["Bearer alpha-1 alpha", "Bearer beta-1 beta"],
            app.Tiltify.ApiCalls
        );
    }

    [TestMethod]
    public async Task CreateApiClient_ReusesATokenUntilItNearsExpiry()
    {
        using Composition app = new();

        await app.ReadPollsAsync(_alpha, testContext.CancellationToken);
        app.Time.Advance(TimeSpan.FromSeconds(7200 - 61));
        await app.ReadPollsAsync(_alpha, testContext.CancellationToken);
        app.Time.Advance(TimeSpan.FromSeconds(2));
        await app.ReadPollsAsync(_alpha, testContext.CancellationToken);

        Assert.AreSequenceEqual(
            ["Bearer alpha-1 alpha", "Bearer alpha-1 alpha", "Bearer alpha-2 alpha"],
            app.Tiltify.ApiCalls
        );
    }

    [TestMethod]
    public async Task CreateApiClient_ChangedSecretFetchesANewToken()
    {
        using Composition app = new();

        await app.ReadPollsAsync(_alpha, testContext.CancellationToken);
        await app.ReadPollsAsync(
            new TiltifyCredentials("alpha", "rotated"),
            testContext.CancellationToken
        );

        Assert.AreSequenceEqual(
            ["Bearer alpha-1 alpha", "Bearer alpha-2 alpha"],
            app.Tiltify.ApiCalls
        );
    }

    [TestMethod]
    public async Task EachApi_AsksForATokenOfItsScope()
    {
        using Composition app = new();

        await app.ReadPollsAsync(_alpha, testContext.CancellationToken);
        _ = await app
            .Factory.CreateCauseApiClient(_alpha)
            .Api.Cause.Current.GetAsync(cancellationToken: testContext.CancellationToken);
        await app.ReadPollsAsync(_alpha, testContext.CancellationToken);

        Assert.AreSequenceEqual(["public", "cause"], app.Tiltify.Scopes);
        Assert.AreSequenceEqual(
            ["Bearer alpha-1 alpha", "Bearer alpha-2 alpha", "Bearer alpha-1 alpha"],
            app.Tiltify.ApiCalls
        );
    }

    [TestMethod]
    public async Task CreateApiClient_ForAUser_SendsTheUsersToken()
    {
        using Composition app = new();

        await app.ReadPollsAsync(
            new TiltifyUserAccess("alpha", static _ => ValueTask.FromResult("user-token")),
            testContext.CancellationToken
        );

        Assert.AreSequenceEqual(["Bearer user-token alpha"], app.Tiltify.ApiCalls);
        Assert.IsEmpty(app.Tiltify.Scopes);
    }

    [TestMethod]
    public void Credentials_ToStringOmitsTheSecret()
    {
        Assert.DoesNotContain("alpha-secret", _alpha.ToString(), StringComparison.Ordinal);
    }

    private sealed class Composition : IDisposable
    {
        private readonly ServiceProvider _services;

        public Composition()
        {
            ServiceCollection services = new();
            _ = services.AddSingleton<TimeProvider>(Time);
            _ = services.AddTiltifyClient(static options =>
                options.BaseUrl = new Uri("https://tiltify.test")
            );
            _ = services
                .AddHttpClient(TiltifyClientFactory.HttpClientName)
                .ConfigurePrimaryHttpMessageHandler(() => Tiltify);
            _services = services.BuildServiceProvider();
            Factory = _services.GetRequiredService<ITiltifyClientFactory>();
        }

        public ManualTime Time { get; } = new();

        public StubTiltify Tiltify { get; } = new();

        public ITiltifyClientFactory Factory { get; }

        public async Task ReadPollsAsync(TiltifyAccess access, CancellationToken ct) =>
            _ = await Factory
                .CreateApiClient(access)
                .Api.Public.Campaigns["camp-1"]
                .Polls.GetAsync(cancellationToken: ct);

        public void Dispose() => _services.Dispose();
    }

    private sealed class ManualTime : TimeProvider
    {
        private DateTimeOffset _now = new(2026, 11, 11, 12, 0, 0, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => _now;

        public void Advance(TimeSpan by) => _now += by;
    }

    /// <summary>Issues numbered tokens per client ID and records each API call's token and Client-Id.</summary>
    private sealed class StubTiltify : HttpMessageHandler
    {
        private readonly Dictionary<string, int> _issued = [with(StringComparer.Ordinal)];

        public List<string> ApiCalls { get; } = [];

        public List<string> Scopes { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            if (request is { RequestUri.AbsolutePath: "/oauth/token", Content: { } content })
            {
                string form = await content.ReadAsStringAsync(cancellationToken);
                var fields = form.Split('&')
                    .Select(static pair => pair.Split('=', 2))
                    .ToDictionary(
                        static pair => pair[0],
                        static pair => Uri.UnescapeDataString(pair[1]),
                        StringComparer.Ordinal
                    );
                string clientId = fields["client_id"];
                Scopes.Add(fields["scope"]);
                int number = _issued[clientId] = _issued.GetValueOrDefault(clientId) + 1;
                return Json(
                    $$"""{ "access_token": "{{clientId}}-{{number.ToString(CultureInfo.InvariantCulture)}}", "token_type": "bearer", "expires_in": 7200 }"""
                );
            }

            ApiCalls.Add(
                $"{request.Headers.Authorization?.ToString()} {request.Headers.GetValues("Client-Id").Single()}"
            );
            return Json("""{ "data": [], "metadata": { "limit": 10 } }""");
        }

        private static HttpResponseMessage Json(string body) =>
            new(HttpStatusCode.OK)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json"),
            };
    }
}
