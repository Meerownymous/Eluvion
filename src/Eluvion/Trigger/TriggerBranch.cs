namespace Eluvion.Trigger;

/// <summary>
/// A trigger that fires one of two triggers: the first where the condition holds, the second where
/// it does not. The condition is asked at every fire, and neither path touches the value.
/// </summary>
public sealed class TriggerBranch(Func<bool> condition, ITrigger onTrue, ITrigger onFalse)
    : TriggerEnvelope(() =>
        (condition() ? onTrue : onFalse).Fire()
    )
{ }
