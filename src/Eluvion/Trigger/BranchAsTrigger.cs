namespace Eluvion.Trigger;

/// <summary>Trigger that fires one of two triggers, chosen by its condition each time it fires.</summary>
public sealed class BranchAsTrigger(Func<bool> condition, ITrigger onTrue, ITrigger onFalse)
    : TriggerEnvelope(() =>
        (condition() ? onTrue : onFalse).Fire()
    )
{ }
