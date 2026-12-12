using System.Net;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Eluvion.Pictures.Tool;

/// <summary>The given template with the given title, footer, cases, the classes of the use case, and its name and doc filled in.</summary>
public sealed class Page(string template, string title, string footer, JsonObject cases, JsonArray uses, string name = "", string doc = "")
{
    /// <summary>The page as HTML.</summary>
    public string Html() =>
        Template(template)
            .Replace(
                "{{TITLE}}",
                WebUtility.HtmlEncode(title)
            )
            .Replace(
                "{{FOOTER}}",
                WebUtility.HtmlEncode(footer)
            )
            .Replace(
                "{{NAME}}",
                WebUtility.HtmlEncode(name)
            )
            .Replace(
                "{{DOC}}",
                WebUtility.HtmlEncode(doc)
            )
            .Replace(
                "/*CASES*/",
                "const st=(n,k,c,x={})=>({n,k,c,...x});\n"
                + $"const NOTHING={Json(JsonValue.Create(DrawnCase.NOTHING))};\n"
                + $"const CASES={Json(cases)};\n"
                + $"const USES={Json(uses)};\n"
                + "if(typeof CLS!=='undefined')CLS.unshift(...USES);\n"
            );

    private static string Json(JsonNode? node) =>
        node!.ToJsonString(new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping })
            .Replace("</", "<\\/");

    private static string Template(string name) =>
        new StreamReader(
            typeof(Page).Assembly.GetManifestResourceStream($"templates/{name}.html")!
        )
            .ReadToEnd();
}
