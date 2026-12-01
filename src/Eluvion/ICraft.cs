namespace Eluvion;

/// <summary>
/// A step that turns the value into another one. The use case's logic lives here.
/// It is the query of the chain: it returns a value and leaves the world alone.
/// </summary>
/// <remarks>
/// Name an implementation after its result — <c>WithAuthor</c>, <c>AsApproved</c>,
/// <c>SanitizedHtml</c> — never after an activity, so no <c>HandlePost</c> and no
/// <c>IsValid</c>. A craft that also writes is two steps: keep the write in an
/// <see cref="IEffect{T}"/>. A decision is cardinality or a union, never a <c>bool</c>
/// the chain carries — no <c>ICraft&lt;T, bool&gt;</c>. Inside the method a comparison is
/// ordinary language; hand it to a branching step.
/// Design rules: https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md
/// </remarks>
public interface ICraft<in TIn, TOut>
{
    /// <summary>The result of transforming the given input.</summary>
    Task<TOut> Yield(TIn ipt);

    /// <summary>This craft with the given trigger appended to fire after transforming. Result is unchanged.</summary>
    ICraft<TIn, TOut> Trigger(ITrigger trigger);

    /// <summary>This craft with the given effect applied to its output after transforming. Result is unchanged.</summary>
    ICraft<TIn, TOut> Effect(IEffect<TOut> effect);

    /// <summary>This craft with its output further transformed by the given craft.</summary>
    ICraft<TIn, TOutNext> Craft<TOutNext>(ICraft<TOut, TOutNext> craft);
}