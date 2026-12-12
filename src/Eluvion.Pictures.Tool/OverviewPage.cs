using System.Net;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// The overview of the given applications under the given title: each one with its cards, the folder its pages stand
/// in, and the use cases no test pictures.
/// </summary>
public sealed class OverviewPage(string title, JsonArray apps)
{
    /// <summary>The page as HTML.</summary>
    public string Html() =>
        new StreamReader(
            typeof(OverviewPage).Assembly.GetManifestResourceStream("templates/overview.html")!
        )
            .ReadToEnd()
            .Replace(
                "{{TITLE}}",
                WebUtility.HtmlEncode(title)
            )
            .Replace(
                "/*OVERVIEW*/",
                $"const OVERVIEW={apps.ToJsonString(new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }).Replace("</", "<\\/")};"
            );
}
