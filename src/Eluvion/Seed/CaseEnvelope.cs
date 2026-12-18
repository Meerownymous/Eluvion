using Tonga;

namespace Eluvion.Seed;

public abstract class CaseEnvelope<TOut>(ISeed<IOptional<TOut>> origin) : SeedEnvelope<IOptional<TOut>>(origin)
{
    public CaseEnvelope(Func<Task<bool>> holds, TOut outcome) : this(
        new AsCase<TOut>(holds, outcome)
    )
    { }

    public CaseEnvelope(Func<bool> holds, TOut outcome) : this(
        new AsCase<TOut>(holds, outcome)
    )
    { }
}
