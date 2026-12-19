using Eluvion.Fact;
using Tonga;
using Tonga.Optional;

namespace Eluvion.Craft;

/// <summary>
/// A case of a switch: the outcome where its condition holds for the value, and nothing where it does not.
/// </summary>
/// <remarks>
/// A case is a selection, one value in and nought or one out, so it is an <see cref="ICraft{TIn,TOut}"/>
/// onto an <see cref="IOptional{T}"/> rather than an interface of its own. The outcome is crafted only
/// where the condition holds. The condition may take its time, such as whether a store holds what the value
/// names. Name a case of your own after the situation it answers and let it wear
/// <see cref="CaseEnvelope{TIn,TOut}"/>. A case that asks about the wish or the memory rather than the
/// value is a seed: <see cref="Eluvion.Seed.AsCase{TOut}"/>.
/// </remarks>
public sealed class AsCase<TIn, TOut>(Func<TIn, Task<bool>> holds, ICraft<TIn, TOut> outcome)
    : CraftEnvelope<TIn, IOptional<TOut>>(async ipt =>
    {
        if (await holds(ipt))
            return new OptFull<TOut>(
                await outcome.Yield(ipt)
            );
        return new OptEmpty<TOut>();
    })
{
    /// <summary>The outcome crafted from the value where the fact holds for it.</summary>
    public AsCase(IFact<TIn> fact, ICraft<TIn, TOut> outcome) : this(
        ipt =>
            Task.FromResult(
                fact.Holds(ipt)
            ),
        outcome
    )
    { }

    /// <summary>The given outcome where the fact holds for the value.</summary>
    public AsCase(IFact<TIn> fact, TOut outcome) : this(
        fact,
        new AsCraft<TIn, TOut>(_ => outcome)
    )
    { }

    /// <summary>The outcome crafted from the value where the condition holds for it.</summary>
    public AsCase(Func<TIn, bool> holds, Func<TIn, TOut> outcome) : this(
        new AsFact<TIn>(holds),
        new AsCraft<TIn, TOut>(outcome)
    )
    { }

    /// <summary>The outcome crafted from the value where the question, which may take its time, holds for it.</summary>
    public AsCase(Func<TIn, Task<bool>> holds, Func<TIn, TOut> outcome) : this(
        holds,
        new AsCraft<TIn, TOut>(outcome)
    )
    { }
}
