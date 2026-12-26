# Tiltify.Client.Sample

Receives Tiltify webhooks and prints them.

```bash
cd samples/Tiltify.Client.Sample
dotnet user-secrets set "Tiltify:SigningSecret" "<value>"
dotnet run --urls http://localhost:5204
```

Tiltify needs a public address. A tunnel gives one, for example with [dev tunnels](https://aka.ms/devtunnels/docs):

```bash
devtunnel host -p 5204 --allow-anonymous
```

Add a webhook for `https://<tunnel>/webhooks/tiltify` to your application on
[app.tiltify.com/developers](https://app.tiltify.com/developers) and subscribe it to a campaign. The signing secret is
shown with the webhook.
