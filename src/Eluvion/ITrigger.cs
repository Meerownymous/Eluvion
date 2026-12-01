namespace Eluvion;


/// <summary>
/// A step that acts without regard to the value — events, notifications.
/// </summary>
/// <remarks>
/// Name an implementation after the thing, not the act — <c>WarehouseNotification</c>,
/// <c>Published&lt;T&gt;</c> — so no <c>NotifyWarehouse</c>. A trigger cannot be taken back,
/// so place one that should only fire if earlier work held after that work, not before it.
/// Design rules: https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md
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