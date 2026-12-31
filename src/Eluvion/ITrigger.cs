namespace Eluvion;

/// <summary>Step that acts regardless of the value.</summary>
/// <remarks>
/// Name it after what it announces: <c>PublishedPost</c>, <c>WarehouseNotification</c>. A trigger can't be taken back,
/// so put it after the work it depends on. Pass the token on to whatever it waits for. The design rules compare it with
/// the other kinds of step: <see
/// href="https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds"> A step is
/// one of five kinds</see>.
/// </remarks>
public interface ITrigger
{
    /// <summary>Fires this trigger.</summary>
    Task Fire(CancellationToken cancel = default);

    /// <summary>This trigger, followed by the given one.</summary>
    ITrigger Trigger(ITrigger trigger);

    /// <summary>Effect that fires this trigger before the given effect acts.</summary>
    IEffect<TIn> Effect<TIn>(IEffect<TIn> effect);

    /// <summary>Craft that fires this trigger before the given craft transforms the input.</summary>
    ICraft<TIn, TOut> Craft<TIn,TOut>(ICraft<TIn, TOut> craft);
}
