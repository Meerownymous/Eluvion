using Eluvion.Trigger;
using Eluvion.Watch;

namespace Eluvion.Seed;

/// <summary>A branch to open on a seed, firing one of two triggers after it yields, the one the condition picks.</summary>
public sealed class TriggerBranchOpening<T>(Func<bool> condition, ITrigger onTrue, ITrigger onFalse)
    : IOpening<ISeed<T>, ISeed<T>>
{
    public ISeed<T> Plain(ISeed<T> origin) =>
        origin.Trigger(
            new TriggerBranch(condition, onTrue, onFalse)
        );

    public ISeed<T> Watched(ISeed<T> origin, IRecording recording) =>
        new TriggerBranchOpening<T>(
            condition,
            new WatchedTrigger(onTrue, recording),
            new WatchedTrigger(onFalse, recording)
        ).Plain(
            new WatchedSeed<T>(origin, recording)
        );
}
