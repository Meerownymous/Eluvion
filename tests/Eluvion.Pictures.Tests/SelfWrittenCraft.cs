using Eluvion.Craft;

namespace Eluvion.Pictures.Tests;

/// <summary>Craft that passes its number on and has its own sentence as ToString.</summary>
public sealed class SelfWrittenCraft() : CraftEnvelope<int, int>(number => number)
{
    public override string ToString() => "a step that speaks of itself";
}
