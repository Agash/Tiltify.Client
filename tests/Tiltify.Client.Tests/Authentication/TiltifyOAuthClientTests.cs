using System.Net;
using System.Text;
using Tiltify.Client.Authentication;

namespace Tiltify.Client.Tests.Authentication;

[TestClass]
public sealed class TiltifyOAuthClientTests(TestContext testContext)
{
    [TestMethod]
    public void BuildAuthorizationUrl_NamesTheAppScopeAndState()
    {
        using StubHandler handler = new();

        Assert.AreEqual(
            "https://v5api.tiltify.com/oauth/authorize?response_type=code&client_id=app&redirect_uri=https%3A%2F%2Fexample.com%2Fback&scope=webhooks%3Awrite&state=s1",
            Client(handler).BuildAuthorizationUrl([TiltifyScopes.WebhooksWrite], "s1").AbsoluteUri
        );
    }

    [TestMethod]
    public async Task ExchangeCodeAsync_ReadsTheTokensAndTheirExpiry()
    {
        using StubHandler handler = new();

        TiltifyToken token = await Client(handler)
            .ExchangeCodeAsync("c1", testContext.CancellationToken);

        Assert.AreEqual("access", token.AccessToken);
        Assert.AreEqual("next", token.RefreshToken);
        Assert.AreEqual(FixedTime.Now.AddHours(2), token.ExpiresAt);
        Assert.AreEqual(
            "POST /oauth/token grant_type=authorization_code&code=c1&redirect_uri=https%3A%2F%2Fexample.com%2Fback&client_id=app&client_secret=hush",
            handler.Request
        );
        Assert.DoesNotContain("access", token.ToString(), StringComparison.Ordinal);
    }

    [TestMethod]
    public async Task RevokeAsync_SendsTheToken()
    {
        using StubHandler handler = new();

        await Client(handler).RevokeAsync("old", testContext.CancellationToken);

        Assert.AreEqual(
            "POST /oauth/revoke token=old&client_id=app&client_secret=hush",
            handler.Request
        );
    }

    private static TiltifyOAuthClient Client(StubHandler handler) =>
        new(
            new HttpClient(handler, disposeHandler: false),
            new TiltifyOAuthOptions
            {
                ClientId = "app",
                ClientSecret = "hush",
                RedirectUri = new Uri("https://example.com/back"),
            },
            new FixedTime()
        );

    private sealed class FixedTime : TimeProvider
    {
        public static DateTimeOffset Now { get; } = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        public string? Request { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            string? form = request.Content is { } content
                ? await content.ReadAsStringAsync(cancellationToken)
                : null;
            Request = $"{request.Method.Method} {request.RequestUri?.AbsolutePath} {form}";
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"access_token":"access","refresh_token":"next","expires_in":7200,"scope":"public","token_type":"bearer","created_at":"2026-12-01T00:00:00Z"}""",
                    Encoding.UTF8,
                    "application/json"
                ),
            };
        }
    }
}
