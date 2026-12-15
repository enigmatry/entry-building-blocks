# Health Checks Building Block

Building Block for using the ASP.Net Health Checks 

## Registration

Use the `AddEntryHealthChecks` extension method on `IServiceCollection` to add the health checks service. It returns an `IHealthChecksBuilder` for adding more checks:

```cs
services.AddEntryHealthChecks(configuration)
    .AddDbContextCheck<AppDbContext>();
```

Then map the `/healthcheck` endpoint with `MapEntryHealthCheck`:

```cs
app.MapEntryHealthCheck(configuration);
```

## Configuration

```json
"HealthChecks": {
  "MaximumAllowedMemoryInMegaBytes": "200",
  "RequiredToken": "<random string, e.g. a GUID>"
}
```

- `RequiredToken` is required: `AddEntryHealthChecks` and `MapEntryHealthCheck` throw an `InvalidOperationException` when it is empty. Every request to the endpoint must send it as a query parameter, `/healthcheck?token=<token>`, which is how Application Insights availability tests call it. A request without the right token gets `401 Unauthorized`. The endpoint checks the token itself and is marked `AllowAnonymous`, so it works without authentication in the host and is unaffected by authorization policies or route groups.
- Treat the token as a secret: keep it out of source control and supply it per environment, e.g. from Azure Key Vault (secret `HealthChecks--RequiredToken`).
- Because the token is in the query string, it can end up in request logs. ASP.NET Core's `Request starting` and `Request finished` log lines include it: set the `Microsoft.AspNetCore.Hosting.Diagnostics` log level to `Warning` or higher, or redact the `token` query parameter. Reverse proxy, gateway and App Service HTTP logs need the same treatment in their own configuration.

## Breaking change: the token is required

`/healthcheck` used to be anonymous when `RequiredToken` was empty, and the `TokenAuthorizationEnabled` setting was never read. The token was checked through an authorization policy, which needed the host's authentication setup and was skipped by `AllowAnonymous` metadata; the endpoint now checks it itself. It is marked `AllowAnonymous`, so authorization required by an enclosing route group no longer applies to it, and output caching is disabled on it. An empty or missing token now fails at startup, so a deployment without its token can no longer expose the endpoint unnoticed. Remove `TokenAuthorizationEnabled` from your configuration and give every environment, including Development and tests, a `RequiredToken`. An application that wants an anonymous health endpoint maps ASP.NET Core's `MapHealthChecks` itself instead of `MapEntryHealthCheck`.
