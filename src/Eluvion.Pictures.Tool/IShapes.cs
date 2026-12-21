using System.Text.Json.Nodes;

namespace Eluvion.Pictures.Tool;

/// <summary>Classes as the shapes page draws them.</summary>
public interface IShapes
{
    /// <summary>The classes of the given names, in their order, each once.</summary>
    JsonArray Of(IEnumerable<string> names);

    /// <summary>The classes of the given names, in their order, each once, closed over what the code of a use case makes them of.</summary>
    JsonArray Of(IEnumerable<string> names, IEnumerable<string> code, string useCase = "");
}
