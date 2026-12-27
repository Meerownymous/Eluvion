using Eluvion.Trigger;

namespace Eluvion.Seed;

/// <summary>A branch to open on a seed, firing one of two triggers after it yields, the one the condition picks.</summary>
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
