namespace Eluvion.Trigger;

/// <summary>A trigger that fires one of two triggers, the one its condition picks at every fire.</summary>
public sealed class BranchAsTrigger(Func<bool> condition, ITrigger onTrue, ITrigger onFalse)
    : TriggerEnvelope(() =>
        (condition() ? onTrue : onFalse).Fire()
    )
{ }
