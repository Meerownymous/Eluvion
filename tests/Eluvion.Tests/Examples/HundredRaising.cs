using Eluvion.Craft;

namespace Eluvion.Tests.Examples;

/// <summary>A craft that keeps its input, and hands a hundred more to the craft after it.</summary>
public sealed class HundredRaising() : CraftEnvelope<int, int>(value => value), ICraft<int, int>
{
    ICraft<int, TOut> ICraft<int, int>.Craft<TOut>(ICraft<int, TOut> craft) =>
        new AsCraft<int, TOut>(value => craft.Yield(value + 100));
}
