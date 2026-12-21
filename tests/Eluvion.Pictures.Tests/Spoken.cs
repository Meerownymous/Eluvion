using Eluvion.Craft;

namespace Eluvion.Pictures.Tests;

/// <summary>A craft that hands on the number it is given, and writes itself as a sentence.</summary>
public sealed class Spoken() : CraftEnvelope<int, int>(number => number)
{
    public override string ToString() => "a step that speaks of itself";
}
