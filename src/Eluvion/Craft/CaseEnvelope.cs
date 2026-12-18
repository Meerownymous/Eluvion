using Eluvion.Fact;
using Tonga;

namespace Eluvion.Craft;

public abstract class CaseEnvelope<TIn, TOut>(ICraft<TIn, IOptional<TOut>> origin)
    : CraftEnvelope<TIn, IOptional<TOut>>(origin)
{
    public CaseEnvelope(IFact<TIn> fact, ICraft<TIn, TOut> outcome) : this(
        new AsCase<TIn, TOut>(fact, outcome)
    )
    { }

    public CaseEnvelope(IFact<TIn> fact, TOut outcome) : this(
        new AsCase<TIn, TOut>(fact, outcome)
    )
    { }

    public CaseEnvelope(Func<TIn, bool> holds, Func<TIn, TOut> outcome) : this(
        new AsCase<TIn, TOut>(holds, outcome)
    )
    { }

    public CaseEnvelope(Func<TIn, Task<bool>> holds, Func<TIn, TOut> outcome) : this(
        new AsCase<TIn, TOut>(holds, outcome)
    )
    { }
}
