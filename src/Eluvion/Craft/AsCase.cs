using Eluvion.Fact;
using Tonga;
using Tonga.Optional;

namespace Eluvion.Craft;

/// <summary>A case that crafts its outcome where a condition holds for the value, and nothing where it does not.</summary>
/// <remarks>A case that knows nothing of the value is a seed: <see cref="Eluvion.Seed.AsCase{TOut}"/>.</remarks>
public sealed class AsCase<TIn, TOut>(Func<TIn, Task<bool>> holds, ICraft<TIn, TOut> outcome)
    : CraftEnvelope<TIn, IOptional<TOut>>(async value =>
    {
        IOptional<TOut> answered = new OptEmpty<TOut>();
        if (await holds(value))
            answered = new OptFull<TOut>(
                await outcome.Yield(value)
            );
        return answered;
    })
{
    /// <summary>The outcome crafted from the value where the fact holds for it.</summary>
    public AsCase(IFact<TIn> fact, ICraft<TIn, TOut> outcome) : this(
        value =>
            Task.FromResult(
                fact.Holds(value)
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
    public AsCase(Func<TIn, bool> holds, Func<TIn, TOut> valueAsOutcome) : this(
        new AsFact<TIn>(holds),
        new AsCraft<TIn, TOut>(valueAsOutcome)
    )
    { }

    /// <summary>The outcome crafted from the value where the question, which may take its time, holds for it.</summary>
    public AsCase(Func<TIn, Task<bool>> holds, Func<TIn, TOut> valueAsOutcome) : this(
        holds,
        new AsCraft<TIn, TOut>(valueAsOutcome)
    )
    { }
}
