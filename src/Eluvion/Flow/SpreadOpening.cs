using Eluvion.Extend;

namespace Eluvion.Flow;

/// <summary>A flow to open on a seed of many values, spawning each of them.</summary>
public sealed class SpreadOpening<T> : IOpening<ISeed<IEnumerable<T>>, IFlow<T>>
{
    public IFlow<T> Opened(ISeed<IEnumerable<T>> origin, IExtending extending) =>
        new ExtendedFlow<T>(
            extending.Extended(
                new Spread<T>(origin)
            ),
            extending
        );
}
