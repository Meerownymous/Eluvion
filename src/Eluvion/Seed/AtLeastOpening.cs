using Eluvion.Effect;
using Eluvion.Opening;

namespace Eluvion.Seed;

/// <summary>Gate to open on a seed, which runs one effect if there are at least as many values as the bound, and another if not.</summary>
public sealed class AtLeastOpening<T>(int bound, IEffect<IEnumerable<T>> onMet, IEffect<IEnumerable<T>> onShort)
    : OpeningEnvelope<ISeed<IEnumerable<T>>, ISeed<IEnumerable<T>>>((origin, extending) =>
        origin.Effect(
            new AtLeast<T>(
                bound,
                extending.Extended(onMet),
                extending.Extended(onShort)
            )
        )
    );
