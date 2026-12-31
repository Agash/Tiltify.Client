# Tiltify.Client

[![NuGet](https://img.shields.io/nuget/v/Tiltify.Client.svg?include_prereleases)](https://www.nuget.org/packages/Tiltify.Client/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE.txt)

The [Tiltify v5 API](https://developers.tiltify.com/) and its webhooks for .NET.

| Package | Holds |
| --- | --- |
| `Tiltify.Client` | Sign-in, the client factory, the webhook handler and its events. |
| `Tiltify.Client.Generated` | The clients of the public, private and cause APIs, generated from Tiltify's contracts. |
| `Tiltify.Client.AspNetCore` | `MapTiltifyWebhook` for ASP.NET Core. |
| `Tiltify.Client.DependencyInjection` | `AddTiltifyClient` for the service collection. |

All run on .NET 11 and .NET 10 and are ready for Native AOT.

## Call the APIs

```csharp
builder.Services.AddTiltifyClient();

ITiltifyClientFactory factory = app.Services.GetRequiredService<ITiltifyClientFactory>();
TiltifyApiClient tiltify = factory.CreateApiClient(new TiltifyCredentials("client-id", "client-secret"));
var polls = await tiltify.Api.Public.Campaigns["campaign-id"].Polls.GetAsync();
foreach (var poll in polls?.Data ?? [])
{
    Console.WriteLine($"{poll.Name}: {poll.AmountRaised?.Value} {poll.AmountRaised?.Currency}");
}
```

| Method | For |
| --- | --- |
| `CreateApiClient` | Campaigns, teams, causes, events and users |
| `CreatePrivateApiClient` | The application's webhook endpoints and relays |
| `CreateCauseApiClient` | A cause's own campaigns and donations |

The access is either the application's `TiltifyCredentials`, whose tokens the library gets, caches per scope and renews,
or `TiltifyUserAccess` with a function that returns a signed-in user's token.

Users sign in through `TiltifyOAuthClient`: `BuildAuthorizationUrl([TiltifyScopes.Public], state)`, then `ExchangeCodeAsync`,
`RefreshAsync` and `RevokeAsync`. A refresh returns a new refresh token; store it.

All requests go through the `IHttpClientFactory` client named `TiltifyClientFactory.HttpClientName`, where you can add a
proxy or handlers.

## Receive webhooks

```csharp
TiltifyWebhookOptions options = new() { SigningSecret = builder.Configuration["Tiltify:SigningSecret"]! };
app.MapTiltifyWebhook("/webhooks/tiltify", options, (received, context, ct) =>
{
    if (received is TiltifyDonationWebhookEvent donation)
    {
        Console.WriteLine($"{donation.Data.DonorName}: {donation.Data.Amount}");
    }

    return Task.CompletedTask;
});
```

| Tiltify's event | Event |
| --- | --- |
| `donation_updated`, relayed donations included | `TiltifyDonationWebhookEvent` |
| `fact_updated` | `TiltifyFactWebhookEvent` |
| anything else, such as `auction_bid_amount_updated` | `TiltifyUnknownWebhookEvent` with its data |

- The event names are in `TiltifyWebhookEventNames`. A donation is sent again when it is moderated or refunded.
- A donation made through a webhook relay carries your key's id and metadata in `Meta` and its `PaymentStatus`.
- `private:` events also carry the donor's email address. `IsPrivate` tells them apart.
- Deliveries signed more than 5 minutes ago are refused as replays; `MaxTimestampAge` changes that.
- Tiltify retries a delivery that gets no 2xx answer twelve times within about an hour, then deactivates the endpoint. A
  genuine delivery the library cannot read is therefore answered with 200 and has a `FailureReason`: log it.

Outside ASP.NET Core, read the request into a `WebhookRequest` and call `TiltifyWebhookHandler.HandleAsync`.

## Development

```bash
dotnet test --solution Tiltify.Client.slnx
scripts/regen-kiota.sh
```

`regen-kiota.sh` downloads Tiltify's contracts to `specs/`, completes them with `scripts/patch-openapi.cs` (the published
ones leave the items of every list untyped) and generates the clients. `--offline` uses the contracts in `specs/`.

[The sample](samples/Tiltify.Client.Sample) prints every webhook.
