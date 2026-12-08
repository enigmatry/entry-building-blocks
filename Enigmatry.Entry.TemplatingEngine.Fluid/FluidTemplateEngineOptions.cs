using Fluid;
using System.Globalization;
using System.Text.Encodings.Web;

namespace Enigmatry.Entry.TemplatingEngine.Liquid;

public class FluidTemplateEngineOptions
{
    public TextEncoder Encoder { get; set; } = HtmlEncoder.Default;
    public MemberNameStrategy MemberNameStrategy { get; set; } = MemberNameStrategies.CamelCase;
    public CultureInfo CultureInfo { get; set; } = CultureInfo.CurrentCulture;
    public TimeZoneInfo TimeZoneInfo { get; set; } = TimeZoneInfo.Local;
}
