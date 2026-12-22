using System.Text.Json.Nodes;

namespace Eluvion.Pictures.Tool;

/// <summary>Something a page of the pictures draws, as the JSON its script reads.</summary>
public interface IDrawing
{
    /// <summary>The drawing as the JSON a page's script reads.</summary>
    JsonNode Json();
}
