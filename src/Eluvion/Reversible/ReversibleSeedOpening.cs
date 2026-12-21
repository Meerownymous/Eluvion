using Eluvion.Extend;

namespace Eluvion.Reversible;

/// <summary>A reversible section to open on a seed, its failed reversals going to the given failure bucket.</summary>
public sealed class ReversibleSeedOpening<T>(IEffect<ReversalFailure<T>> failureBucket)
    : IOpening<ISeed<T>, IReversibleSeed<T, T>>
{
    public IReversibleSeed<T, T> Opened(ISeed<T> origin, IExtending extending) =>
        new ExtendedReversibleSeed<T, T>(
            new OpenedReversibleSeed<T, T>(
                origin,
                new AsReversible<T>(
                    extending.Extended(failureBucket)
                )
            ),
            extending
        );
}
