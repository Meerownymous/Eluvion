using Eluvion.Extend;

namespace Eluvion.Flow;

/// <summary>A flow to open on a seed of an async sequence, spawning each of its values.</summary>
public sealed class AsyncSpreadOpening<T> : IOpening<ISeed<IAsyncEnumerable<T>>, IFlow<T>>
{
    public IFlow<T> Opened(ISeed<IAsyncEnumerable<T>> origin, IExtending extending) =>
        new ExtendedFlow<T>(
            extending.Extended(
                new Spread<T>(origin)
            ),
            extending
        );
}
