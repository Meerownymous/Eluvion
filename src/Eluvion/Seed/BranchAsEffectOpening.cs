using Eluvion.Effect;
using Eluvion.Opening;

namespace Eluvion.Seed;

/// <summary>Branch to open on a seed, which acts on its value with one of two effects, chosen by the condition.</summary>
public sealed class BranchAsEffectOpening<T>(Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse)
    : OpeningEnvelope<ISeed<T>, ISeed<T>>((origin, extending) =>
        origin.Effect(
            new BranchAsEffect<T>(
                condition,
                extending.Extended(onTrue),
                extending.Extended(onFalse)
            )
        )
    );

public static partial class SeedSmarts
{
    /// <summary>This seed, followed by one of two effects on its value, chosen by the condition at every yield.</summary>
    public static ISeed<TSeed> Branch<TSeed>(
        this ISeed<TSeed> origin, Func<bool> condition, IEffect<TSeed> onTrue, IEffect<TSeed> onFalse
    ) =>
        origin.Opened(new BranchAsEffectOpening<TSeed>(condition, onTrue, onFalse));
}
