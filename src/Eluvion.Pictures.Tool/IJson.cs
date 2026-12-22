using System.Text.Json.Nodes;

namespace Eluvion.Pictures.Tool;

/// <summary>A value as JSON for a page.</summary>
public interface IJson
{
    /// <summary>The value as a node of the page's JSON.</summary>
    JsonNode Node();
}
