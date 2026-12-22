using System.Net;
using System.Text.Json.Nodes;
using Tonga.IO;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The overview of the given applications, each with its cards, the folder of its pages and the use cases no test pictures.</summary>
public sealed class OverviewPage(string title, JsonArray apps) : IHtmlPage
{
    public string Html() =>
        new Resource("Templates/overview.html", typeof(OverviewPage))
            .AsText()
            .AsReplaced(
                "{{TITLE}}",
                WebUtility.HtmlEncode(title)
            ).AsReplaced("/*OVERVIEW*/", $"const OVERVIEW={new ScriptSafeJson(apps).Str()};")
            .Str();
}
