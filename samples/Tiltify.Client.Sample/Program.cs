// Prints every Tiltify webhook. README.md beside this file says how to run it.
using Tiltify.Client.AspNetCore;
using Tiltify.Client.DependencyInjection;
using Tiltify.Client.Events;
using Tiltify.Client.Options;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddTiltifyClient();
await using WebApplication app = builder.Build();

string Setting(string key) =>
    app.Configuration[key]
    ?? throw new InvalidOperationException(
        $"Set {key} first: dotnet user-secrets set \"{key}\" \"<value>\""
    );

TiltifyWebhookOptions options = new() { SigningSecret = Setting("Tiltify:SigningSecret") };
app.MapTiltifyWebhook("/webhooks/tiltify", options, (received, context, cancellationToken) =>
    Console.Out.WriteLineAsync(Describe(received).AsMemory(), cancellationToken)
);
await app.RunAsync();

static string Describe(TiltifyWebhookEvent received) =>
    received switch
    {
        TiltifyDonationWebhookEvent { Data: { } donation } =>
            $"{donation.DonorName} donated {donation.Amount?.Value} {donation.Amount?.Currency}: {donation.DonorComment}",
        TiltifyFactWebhookEvent { Data: { } fact } =>
            $"{fact.Name} has raised {fact.TotalAmountRaised?.Value} {fact.TotalAmountRaised?.Currency}",
        _ => received.EventName,
    };
