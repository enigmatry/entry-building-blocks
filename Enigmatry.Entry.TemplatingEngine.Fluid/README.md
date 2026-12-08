# Fluid template building block

Building Block with startup extensions for a fluid templating engine.

## Registration

You can use the `AddFluidTemplateEngine` extension method on `IServiceCollection` to add a fluid template engine to the IoC container. 
This extension method will also configure the fluid template engine and fluid template provider:

```csharp
public void ConfigureServices(IServiceCollection services)
{
    ...
    services.AddFluidTemplateEngine();
}
```

## FluidTemplateEngineOptions

Optionally, you can also register custom options for the fluid template engine:

```csharp
var options = new FluidTemplateEngineOptions
{
    MemberNameStrategy = MemberNameStrategies.SnakeCase,
    CultureInfo = CultureInfo.GetCultureInfo("nl-NL"),
    TimeZoneInfo = TimeZoneInfo.Utc,
    ValueConverters =
    [
        value => value is Enum e ? new StringValue(e.GetDescription()) : null,
        value => value is DateTimeOffset dateTime
            ? TimeZoneInfo.ConvertTimeFromUtc(dateTime.UtcDateTime.ToUniversalTime(), TimeZoneInfo.Utc)
                .ToString("dd-MM-yyyy HH:mm:ss", CultureInfo.GetCultureInfo("nl-NL"))
            : null
    ]
};
services.AddSingleton(Options.Create(options));
```

Default values are:
```csharp
var options = new FluidTemplateEngineOptions
{
    Encoder = HtmlEncoder.Default,
    MemberNameStrategy = MemberNameStrategies.CamelCase,
    CultureInfo = CultureInfo.InvariantCulture,
    TimeZoneInfo = TimeZoneInfo.Local,
    ValueConverters = new List<Func<object, object>>()
};
```

## Output encoding

Every value a template outputs is HTML-encoded, so a model value cannot inject markup into the result. Markup written in the template itself is left as it is:

```liquid
<p>Hello {{ full_name }}</p>
```

With `FullName = "<b>Jane</b>"` this renders `<p>Hello &lt;b&gt;Jane&lt;/b&gt;</p>`.

- **Trusted HTML in a value:** `{{ signature_html | raw }}` outputs the value unencoded. Use it only for HTML your application produced, never for user input.
- **One render in another format**, such as an email subject: pass the encoder, `RenderAsync(pattern, model, NullEncoder.Default)`.
- **Plain-text output everywhere:** set `options.Encoder = NullEncoder.Default`.
- **Non-ASCII characters** are written as numeric entities (`é` as `&#xE9;`). To keep them readable in the source, set `options.Encoder = HtmlEncoder.Create(UnicodeRanges.All)`.

Upgrading from a version that did not encode: add `| raw` where a template outputs an HTML fragment from the model, and stop encoding values before they reach the engine, or they are encoded twice.
