using System.Text.Encodings.Web;

namespace Enigmatry.Entry.TemplatingEngine.Liquid;

public interface ITemplatingEngine
{
    Task<string> RenderAsync<T>(string pattern, T model);
    Task<string> RenderAsync<T>(string pattern, T model, TextEncoder encoder);
}
