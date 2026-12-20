using Tonga;

namespace Eluvion.Seed;

/// <summary>A case on its own, delegating to another one.</summary>
public abstract class CaseEnvelope<TOut>(ISeed<IOptional<TOut>> inner) : SeedEnvelope<IOptional<TOut>>(inner)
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
