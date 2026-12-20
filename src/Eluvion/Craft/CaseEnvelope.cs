using Eluvion.Fact;
using Tonga;

namespace Eluvion.Craft;

/// <summary>A case on the value, delegating to another one.</summary>
public abstract class CaseEnvelope<TIn, TOut>(ICraft<TIn, IOptional<TOut>> inner)
    : CraftEnvelope<TIn, IOptional<TOut>>(inner)
{
    public CaseEnvelope(IFact<TIn> fact, ICraft<TIn, TOut> outcome) : this(
        new AsCase<TIn, TOut>(fact, outcome)
    )
    { }

    public CaseEnvelope(IFact<TIn> fact, TOut outcome) : this(
        new AsCase<TIn, TOut>(fact, outcome)
    )
    { }

    public CaseEnvelope(Func<TIn, bool> holds, Func<TIn, TOut> valueAsOutcome) : this(
        new AsCase<TIn, TOut>(holds, valueAsOutcome)
    )
    { }

    public CaseEnvelope(Func<TIn, Task<bool>> holds, Func<TIn, TOut> valueAsOutcome) : this(
        new AsCase<TIn, TOut>(holds, valueAsOutcome)
    )
    { }
}
