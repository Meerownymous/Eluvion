using Eluvion.Trigger;

namespace Eluvion.Seed;

/// <summary>Branch to open on a seed, which fires one of two triggers after it yields, chosen by the condition.</summary>
public sealed class BranchAsTriggerOpening<T>(Func<bool> condition, ITrigger onTrue, ITrigger onFalse)
    : IOpening<ISeed<T>, ISeed<T>>
{
    public ISeed<T> Opened(ISeed<T> origin, IExtending extending) =>
        origin.Trigger(
            new BranchAsTrigger(
                condition,
                extending.Extended(onTrue),
                extending.Extended(onFalse)
            )
        );
}
