using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>JSON that is safe inside a page's script, because no closing tag in it can end the script.</summary>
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
