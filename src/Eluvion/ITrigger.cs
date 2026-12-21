namespace Eluvion;

/// <summary>A step that acts without regard to the value.</summary>
/// <remarks>
/// Name it for what it announces: <c>PublishedPost</c>, <c>WarehouseNotification</c>. Nothing takes a trigger back, so it
/// stands behind the work it depends on.
/// The design rules set it beside the other kinds of step:
/// <see href="https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds">
/// A step is one of five kinds</see>.
/// </remarks>
public interface ITrigger
{
    /// <summary>Fires this trigger.</summary>
    Task Fire();

    /// <summary>This trigger with the given trigger appended to fire after itself.</summary>
    ITrigger Trigger(ITrigger trigger);

    /// <summary>An effect that fires this trigger before delegating to the given effect.</summary>
    IEffect<TIn> Effect<TIn>(IEffect<TIn> effect);

    /// <summary>A craft that fires this trigger before passing input through the given craft.</summary>
    ICraft<TIn, TOut> Craft<TIn,TOut>(ICraft<TIn, TOut> craft);
}
