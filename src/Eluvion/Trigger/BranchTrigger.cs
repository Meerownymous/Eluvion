namespace Eluvion.Trigger;

/// <summary>A trigger with one of two triggers fired after it, the one the condition picks at every fire.</summary>
public sealed class BranchTrigger(ITrigger origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse) : TriggerEnvelope(
    origin.Trigger(
        new TriggerBranch(condition, onTrue, onFalse)
    )
);
