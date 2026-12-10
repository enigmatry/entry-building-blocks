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

- `RequiredToken` is required: `AddEntryHealthChecks` and `MapEntryHealthCheck` throw an `InvalidOperationException` when it is empty. Every request to the endpoint must send it as a query parameter, `/healthcheck?token=<token>`, which is how Application Insights availability tests call it.
- Treat the token as a secret: keep it out of source control and supply it per environment, e.g. from Azure Key Vault (secret `HealthChecks--RequiredToken`).

## Breaking change: the token is required

`/healthcheck` used to be anonymous when `RequiredToken` was empty, and the `TokenAuthorizationEnabled` setting was never read. An empty or missing token now fails at startup, so a deployment without its token can no longer expose the endpoint unnoticed. Remove `TokenAuthorizationEnabled` from your configuration and give every environment, including Development and tests, a `RequiredToken`. An application that wants an anonymous health endpoint maps ASP.NET Core's `MapHealthChecks` itself instead of `MapEntryHealthCheck`.
