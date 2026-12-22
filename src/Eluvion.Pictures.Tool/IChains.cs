namespace Eluvion.Pictures.Tool;

/// <summary>The chains of use cases.</summary>
public interface IChains
{
    /// <summary>Every use case, by the name of its class.</summary>
    IReadOnlyDictionary<string, Chain> All();
}
