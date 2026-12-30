using System.Net;
using System.Text.Json.Nodes;
using Tonga.IO;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>Page of one use case, made of a template and the title, footer, cases, classes, name and doc to fill in.</summary>
public sealed class UseCasePage(string template, string title, string footer, JsonObject cases, JsonArray uses, string name = "", string doc = "") : IHtmlPage
{
    public string Html() =>
        new Resource($"Templates/{template}.html", typeof(UseCasePage))
            .AsText()
            .AsReplaced(
                "{{TITLE}}",
                WebUtility.HtmlEncode(title)
            ).AsReplaced(
                "{{FOOTER}}",
                WebUtility.HtmlEncode(footer)
            ).AsReplaced(
                "{{NAME}}",
                WebUtility.HtmlEncode(name)
            ).AsReplaced(
                "{{DOC}}",
                WebUtility.HtmlEncode(doc)
            ).AsReplaced(
                "/*CASES*/",
                "const st=(n,k,c,x={})=>({n,k,c,...x});\n"
                + $"const NOTHING={new ScriptSafeJson(JsonValue.Create(new InboundYield().Str())).Str()};\n"
                + $"const CASES={new ScriptSafeJson(cases).Str()};\n"
                + $"const USES={new ScriptSafeJson(uses).Str()};\n"
                + "if(typeof CLS!=='undefined')CLS.unshift(...USES);\n"
            ).Str();
}
