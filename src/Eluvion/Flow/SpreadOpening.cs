using Eluvion.Watch;

namespace Eluvion.Flow;

/// <summary>Flow to open on a seed of many values, which spawns each of them.</summary>
public sealed class SpreadOpening<T> : IOpening<ISeed<IEnumerable<T>>, IFlow<T>>
{
    public IFlow<T> Opened(ISeed<IEnumerable<T>> origin, IExtending extending) =>
        new ExtendedFlow<T>(
            extending.Extended(new Spread<T>(origin)),
            extending
        );
}
