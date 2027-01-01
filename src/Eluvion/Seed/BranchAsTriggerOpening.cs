using Eluvion.Opening;
using Eluvion.Trigger;

namespace Eluvion.Seed;

/// <summary>Branch to open on a seed, which fires one of two triggers after it yields, chosen by the condition.</summary>
public sealed class BranchAsTriggerOpening<T>(Func<bool> condition, ITrigger onTrue, ITrigger onFalse)
    : OpeningEnvelope<ISeed<T>, ISeed<T>>((origin, extending) =>
        origin.Trigger(
            new BranchAsTrigger(
                condition,
                extending.Extended(onTrue),
                extending.Extended(onFalse)
            )
        )
    );

public static partial class SeedSmarts
{
    /// <summary>This seed, followed by one of two triggers, chosen by the condition at every yield.</summary>
    public static ISeed<TSeed> Branch<TSeed>(
        this ISeed<TSeed> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        origin.Opened(new BranchAsTriggerOpening<TSeed>(condition, onTrue, onFalse));
}
