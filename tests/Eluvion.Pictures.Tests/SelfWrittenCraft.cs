using Eluvion.Craft;

namespace Eluvion.Pictures.Tests;

/// <summary>A craft that writes itself as a sentence of its own and hands on the number it is given.</summary>
public sealed class SelfWrittenCraft() : CraftEnvelope<int, int>(number => number)
{
    public override string ToString() => "a step that speaks of itself";
}
