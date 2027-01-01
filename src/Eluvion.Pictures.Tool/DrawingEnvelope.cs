using System.Text.Json.Nodes;

namespace Eluvion.Pictures.Tool;

/// <summary>Drawing with the JSON that the given function makes.</summary>
public abstract class DrawingEnvelope(Func<JsonNode> json) : IDrawing
{
    public JsonNode Json() => json();
}
