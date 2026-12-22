using System.Net;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Eluvion.Pictures.Tool;

/// <summary>The overview of the given applications, each with its cards, the folder of its pages and the use cases no test pictures.</summary>
public sealed class OverviewPage(string title, JsonArray apps) : IHtmlPage
{
    public string Html() =>
        new EmbeddedText("templates/overview.html")
            .Text()
            .Replace(
                "{{TITLE}}",
                WebUtility.HtmlEncode(title)
            ).Replace(
                "/*OVERVIEW*/",
                $"const OVERVIEW={apps.ToJsonString(new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }).Replace("</", "<\\/")};"
            );
}
