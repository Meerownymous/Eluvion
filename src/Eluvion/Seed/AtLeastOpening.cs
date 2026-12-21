using Eluvion.Effect;

namespace Eluvion.Seed;

/// <summary>A count to open on a seed, acting with one effect where it holds the bound of values or more, and another otherwise.</summary>
public sealed class AtLeastOpening<T>(int bound, IEffect<IEnumerable<T>> onMet, IEffect<IEnumerable<T>> onShort)
    : IOpening<ISeed<IEnumerable<T>>, ISeed<IEnumerable<T>>>
{
    public ISeed<IEnumerable<T>> Opened(ISeed<IEnumerable<T>> origin, IExtending extending) =>
        origin.Effect(
            new AtLeast<T>(
                bound,
                extending.Extended(onMet),
                extending.Extended(onShort)
            )
        );
}
