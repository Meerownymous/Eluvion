namespace Eluvion.Trigger;

/// <summary>Trigger that fires one of two triggers, chosen by its condition each time it fires.</summary>
public sealed class BranchAsTrigger(Func<bool> condition, ITrigger onTrue, ITrigger onFalse)
    : TriggerEnvelope(cancel =>
        (condition() ? onTrue : onFalse).Fire(cancel)
    )
{ }

public static partial class TriggerSmarts
{
    /// <summary>This trigger, followed by one of two triggers, chosen by the condition each time it fires.</summary>
    public static ITrigger Branch(
        this ITrigger origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        origin.Trigger(new BranchAsTrigger(condition, onTrue, onFalse));
}
