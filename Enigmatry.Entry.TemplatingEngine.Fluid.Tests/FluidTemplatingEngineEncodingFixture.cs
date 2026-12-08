using System.Text.Encodings.Web;
using Enigmatry.Entry.TemplatingEngine.Liquid;
using Fluid;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace Enigmatry.Entry.TemplatingEngine.Fluid.Tests;

[Category("unit")]
internal class FluidTemplatingEngineEncodingFixture
{
    private const string Markup = "<a href='x'>y</a>";
    private const string EncodedMarkup = "&lt;a href=&#x27;x&#x27;&gt;y&lt;/a&gt;";

    private readonly object _model = new { Value = Markup };
    private ServiceProvider _provider = null!;
    private IServiceScope _scope = null!;

    [TearDown]
    public void TearDown()
    {
        _scope.Dispose();
        _provider.Dispose();
    }

    [TestCase("{{ value }}", EncodedMarkup)]
    [TestCase("<p>{{ value }}</p>", $"<p>{EncodedMarkup}</p>")]
    [TestCase("{{ value | upcase }}", "&lt;A HREF=&#x27;X&#x27;&gt;Y&lt;/A&gt;")]
    [TestCase("{{ value | raw }}", Markup)]
    [TestCase("{{ value | escape }}", "&lt;a href=&#39;x&#39;&gt;y&lt;/a&gt;")]
    [TestCase("{% capture captured %}{{ value }}{% endcapture %}{{ captured }}", EncodedMarkup)]
    [TestCase("{% assign assigned = value %}{{ assigned }}", EncodedMarkup)]
    public async Task ModelValuesAreHtmlEncodedByDefault(string template, string expected)
    {
        var engine = CreateEngine(_ => { });

        var result = await engine.RenderAsync(template, _model);

        result.ShouldBe(expected);
    }

    [Test]
    public async Task ConfiguredEncoderReplacesTheDefault()
    {
        var engine = CreateEngine(options => options.Encoder = NullEncoder.Default);

        var result = await engine.RenderAsync("{{ value }}", _model);

        result.ShouldBe(Markup);
    }

    [Test]
    public async Task EncoderPassedToRenderOverridesTheConfiguredOne()
    {
        var engine = CreateEngine(_ => { });

        var result = await engine.RenderAsync("{{ value }}", _model, NullEncoder.Default);

        result.ShouldBe(Markup);
    }

    [Test]
    public async Task EncoderPassedToRenderEncodesWhenTheConfiguredOneDoesNot()
    {
        var engine = CreateEngine(options => options.Encoder = NullEncoder.Default);

        var result = await engine.RenderAsync("{{ value }}", _model, HtmlEncoder.Default);

        result.ShouldBe(EncodedMarkup);
    }

    private ITemplatingEngine CreateEngine(Action<FluidTemplateEngineOptions> configureOptions)
    {
        var services = new ServiceCollection();
        _ = services.AddLogging();
        services.AddLiquidTemplatingEngine(configureOptions);

        _provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        _scope = _provider.CreateScope();
        return _scope.ServiceProvider.GetRequiredService<ITemplatingEngine>();
    }
}
