using System.Runtime.CompilerServices;
using Eluvion.Fact;
using Tonga;
using Tonga.Optional;

namespace Eluvion.Craft;

/// <summary>Case that crafts its outcome if a condition holds for the value, and nothing otherwise.</summary>
/// <remarks>A case that knows nothing of the value is a seed: <see cref="Eluvion.Seed.ConditionalSeed{TOut}"/>.</remarks>
[method: OverloadResolutionPriority(1)]
public sealed class ConditionalCraft<TIn, TOut>(Func<TIn, CancellationToken, Task<bool>> holds, ICraft<TIn, TOut> outcome)
    : CraftEnvelope<TIn, IOptional<TOut>>(async (value, cancel) =>
    {
        IOptional<TOut> answered = new OptEmpty<TOut>();
        if (await holds(value, cancel))
        {
            cancel.ThrowIfCancellationRequested();
            answered = new OptFull<TOut>(
                await outcome.Yield(value, cancel)
            );
        }
        return answered;
    })
{
    /// <summary>Outcome crafted from the value if the async condition holds for it.</summary>
    public ConditionalCraft(Func<TIn, Task<bool>> holds, ICraft<TIn, TOut> outcome) : this((value, _) => holds(value), outcome)
    { }

    /// <summary>Outcome crafted from the value if the fact holds for it.</summary>
    public ConditionalCraft(IFact<TIn> fact, ICraft<TIn, TOut> outcome) : this(
        (value, _) =>
            Task.FromResult(
                fact.Holds(value)
            ),
        outcome
    )
    { }

    /// <summary>Given outcome if the fact holds for the value.</summary>
    public ConditionalCraft(IFact<TIn> fact, TOut outcome) : this(fact, new AsCraft<TIn, TOut>(_ => outcome))
    { }

    /// <summary>Outcome crafted from the value if the condition holds for it.</summary>
    public ConditionalCraft(Func<TIn, bool> holds, Func<TIn, TOut> valueAsOutcome) : this(new AsFact<TIn>(holds), new AsCraft<TIn, TOut>(valueAsOutcome))
    { }

    /// <summary>Outcome crafted from the value if the async condition holds for it.</summary>
    public ConditionalCraft(Func<TIn, Task<bool>> holds, Func<TIn, TOut> valueAsOutcome) : this(holds, new AsCraft<TIn, TOut>(valueAsOutcome))
    { }

    /// <summary>Outcome crafted from the value if the cancellable async condition holds for it.</summary>
    [OverloadResolutionPriority(1)]
    public ConditionalCraft(Func<TIn, CancellationToken, Task<bool>> holds, Func<TIn, TOut> valueAsOutcome) : this(
        holds, new AsCraft<TIn, TOut>(valueAsOutcome)
    )
    { }
}
