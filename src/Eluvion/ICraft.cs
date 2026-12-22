namespace Eluvion;

/// <summary>A step that turns the value into another one.</summary>
/// <remarks>
/// Name it for its result: <c>WithAuthor</c>, <c>OrderAsApproved</c>. It leaves the world alone, so a write stands
/// in an <see cref="IEffect{T}"/>. A decision is a count or a union.
/// The design rules set it beside the other kinds of step:
/// <see href="https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds">
/// A step is one of five kinds</see>.
/// </remarks>
public interface ICraft<in TIn, TOut>
{
    /// <summary>The result of transforming the given input.</summary>
    Task<TOut> Yield(TIn value);

    /// <summary>This craft with the given trigger fired after transforming.</summary>
    ICraft<TIn, TOut> Trigger(ITrigger trigger);

    /// <summary>This craft with the given effect applied to its output after transforming.</summary>
    ICraft<TIn, TOut> Effect(IEffect<TOut> effect);

    /// <summary>This craft with its output further transformed by the given craft.</summary>
    ICraft<TIn, TOutNext> Craft<TOutNext>(ICraft<TOut, TOutNext> craft);
}
