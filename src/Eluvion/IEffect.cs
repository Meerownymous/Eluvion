namespace Eluvion;

/// <summary>A step that acts on the world outside and lets the value travel on unchanged.</summary>
/// <remarks>
/// Name it for the state it reaches: <c>InRepo</c>, <c>ReservedStock</c>. A write that makes a new value, such as an id, is
/// an <see cref="ICraft{TIn,TOut}"/>. A check that fails throws.
/// The design rules set it beside the other kinds of step:
/// <see href="https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds">
/// A step is one of five kinds</see>.
/// </remarks>
public interface IEffect<TIn>
{
    /// <summary>Acts on the world outside with the given input.</summary>
    Task Act(TIn value);

    /// <summary>This effect with the given trigger appended to fire after acting.</summary>
    IEffect<TIn> Trigger(ITrigger trigger);

    /// <summary>This effect with the given effect appended to act on the same input.</summary>
    IEffect<TIn> Effect(IEffect<TIn> effect);

    /// <summary>A craft that applies this effect to its input before passing it through the given craft.</summary>
    ICraft<TIn, TCrafted> Craft<TCrafted>(ICraft<TIn, TCrafted> craft);
}
