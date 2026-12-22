using System.Text.Json.Nodes;

namespace Eluvion.Pictures.Tool;

/// <summary>A use case as the overview shows it.</summary>
public interface ICard
{
    /// <summary>The card as the overview page reads it.</summary>
    JsonObject Card();
}
