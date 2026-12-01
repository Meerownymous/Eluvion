namespace Eluvion;

/// <summary>
/// A step that acts on the world outside — stores, indexes, writes — and lets the value
/// travel on unchanged. It is a command of the chain: it returns nothing.
/// </summary>
/// <remarks>
/// Name an implementation after the state it establishes — <c>InRepo</c>,
/// <c>ReservedStock</c>, <c>InSearchIndex</c> — never after an activity. If the write
/// produces a new value, such as an assigned id, it is an <see cref="ICraft{TIn,TOut}"/>
/// instead. A failed check throws; it does not return a <c>bool</c>.
/// Design rules: https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md
/// </remarks>
public interface IEffect<TIn>
{
    /// <summary>Acts on the world outside with the given input.</summary>
    Task Act(TIn ipt);

    /// <summary>This effect with the given trigger appended to fire after acting.</summary>
    IEffect<TIn> Trigger(ITrigger trigger);

    /// <summary>This effect with the given effect appended to act on the same input.</summary>
    IEffect<TIn> Effect(IEffect<TIn> effect);

    /// <summary>A craft that applies this effect to its input before passing it through the given craft.</summary>
    ICraft<TIn, TCrafted> Craft<TCrafted>(ICraft<TIn, TCrafted> craft);
}