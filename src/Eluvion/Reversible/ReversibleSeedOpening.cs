using Eluvion.Opening;
using Eluvion.Watch;

namespace Eluvion.Reversible;

/// <summary>Reversible section to open on a seed, which sends its failed reversals to the given failure bucket.</summary>
public sealed class ReversibleSeedOpening<T>(IEffect<ReversalFailure<T>> failureBucket)
    : OpeningEnvelope<ISeed<T>, IReversibleSeed<T, T>>((origin, extending) =>
        new ExtendedReversibleSeed<T, T>(
            new OpenedReversibleSeed<T, T>(
                origin,
                new AsReversible<T>(
                    extending.Extended(failureBucket)
                )
            ),
            extending
        )
    );
