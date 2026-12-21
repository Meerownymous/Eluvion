using System.Text.Json.Nodes;

namespace Eluvion.Pictures.Tool;

/// <summary>A pictured run of a use case as the pages draw it.</summary>
public interface ICase
{
    /// <summary>What came out of the run, or what escaped it; none where the picture tells neither.</summary>
    IEnumerable<string> End();

    /// <summary>The case: its title, its side, its rings, its runs and what came out.</summary>
    JsonObject Case();
}
