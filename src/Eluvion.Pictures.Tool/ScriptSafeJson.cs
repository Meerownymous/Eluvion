using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The given JSON as the script of a page holds it, where no closing tag in it ends the script.</summary>
public sealed class ScriptSafeJson(JsonNode json) : TextEnvelope(
    new Replaced(
        new AsText(() =>
            json.ToJsonString(
                new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }
            )
        ),
        "</",
        "<\\/"
    )
);
