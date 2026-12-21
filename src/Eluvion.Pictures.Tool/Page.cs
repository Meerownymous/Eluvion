using System.Net;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Eluvion.Pictures.Tool;

/// <summary>The given template with the given title, footer, cases, the classes of the use case, and its name and doc filled in.</summary>
public sealed class Page(string template, string title, string footer, JsonObject cases, JsonArray uses, string name = "", string doc = "") : IHtmlPage
{
    // what a case says before its first run, as every drawn case does
    private const string NOTHING = "Yield goes in, layer by layer. Nothing happens yet.";

    public string Html() =>
        Template(template)
            .Replace(
                "{{TITLE}}",
                WebUtility.HtmlEncode(title)
            ).Replace(
                "{{FOOTER}}",
                WebUtility.HtmlEncode(footer)
            ).Replace(
                "{{NAME}}",
                WebUtility.HtmlEncode(name)
            ).Replace(
                "{{DOC}}",
                WebUtility.HtmlEncode(doc)
            ).Replace(
                "/*CASES*/",
                "const st=(n,k,c,x={})=>({n,k,c,...x});\n"
                + $"const NOTHING={JsonSerializer.Serialize(NOTHING, options)};\n"
                + $"const CASES={Json(cases)};\n"
                + $"const USES={Json(uses)};\n"
                + "if(typeof CLS!=='undefined')CLS.unshift(...USES);\n"
            );

    private readonly JsonSerializerOptions options = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private string Json(JsonNode node) =>
        node.ToJsonString(options)
            .Replace("</", "<\\/");

    private static string Template(string name) =>
        new EmbeddedText($"templates/{name}.html")
            .Text();
}
