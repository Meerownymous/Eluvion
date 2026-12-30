using System.Text.Json.Nodes;

namespace Eluvion.Pictures.Tool;

/// <summary>Something that a page of the pictures draws, as JSON for the page's script.</summary>
public interface IDrawing
{
    /// <summary>Drawing as JSON for the page's script.</summary>
    JsonNode Json();
}
