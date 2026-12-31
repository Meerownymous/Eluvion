namespace Eluvion;

/// <summary>Step that turns the value into another one.</summary>
/// <remarks>
/// Name it after its result: <c>WithAuthor</c>, <c>OrderAsApproved</c>. It changes nothing outside, so a write belongs
/// in an <see cref="IEffect{T}"/>. Pass the token on to whatever it waits for. A decision is a count or a union. The
/// design rules compare it with the other kinds of step: <see
/// href="https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-step-is-one-of-five-kinds"> A step is
/// one of five kinds</see>.
/// </remarks>
public interface ICraft<in TIn, TOut>
{
    /// <summary>Result of transforming the given input.</summary>
    Task<TOut> Yield(TIn value, CancellationToken cancel = default);

    /// <summary>This craft, followed by the given trigger.</summary>
    ICraft<TIn, TOut> Trigger(ITrigger trigger);

    /// <summary>This craft, followed by the given effect on its output.</summary>
    ICraft<TIn, TOut> Effect(IEffect<TOut> effect);

    /// <summary>This craft, with its output transformed further by the given craft.</summary>
    ICraft<TIn, TOutNext> Craft<TOutNext>(ICraft<TOut, TOutNext> craft);
}
