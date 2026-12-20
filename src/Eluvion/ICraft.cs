namespace Eluvion;

/// <summary>A step that turns the value into another one.</summary>
/// <remarks>
/// Name it for its result: <c>WithAuthor</c>, <c>AsApproved</c>. It leaves the world alone, so a write stands in an
/// <see cref="IEffect{T}"/>. A decision is a count or a union in place of a <c>bool</c>.
/// </remarks>
public interface ICraft<in TIn, TOut>
{
    /// <summary>The result of transforming the given input.</summary>
    Task<TOut> Yield(TIn ipt);

    /// <summary>This craft with the given trigger fired after transforming.</summary>
    ICraft<TIn, TOut> Trigger(ITrigger trigger);

    /// <summary>This craft with the given effect applied to its output after transforming.</summary>
    ICraft<TIn, TOut> Effect(IEffect<TOut> effect);

    /// <summary>This craft with its output further transformed by the given craft.</summary>
    ICraft<TIn, TOutNext> Craft<TOutNext>(ICraft<TOut, TOutNext> craft);
}
