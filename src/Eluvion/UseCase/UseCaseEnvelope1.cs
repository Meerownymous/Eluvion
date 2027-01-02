using Eluvion.Seed;

namespace Eluvion.UseCase;

/// <summary>Use case without a wish that behaves like the given one.</summary>
public abstract class UseCaseEnvelope<TOutcome>(IUseCase<ValueTuple, TOutcome> inner) : IUseCase<ValueTuple, TOutcome>
{
    /// <summary>Use case with a chain that the given function builds on a seed without a value.</summary>
    public UseCaseEnvelope(Func<ISeed<ValueTuple>, ISeed<TOutcome>> startAsChain) : this(
        new AsUseCase<ValueTuple, TOutcome>(startAsChain)
    )
    { }

    /// <summary>Use case with a chain that ends in the section the given function builds, and finishes it.</summary>
    public UseCaseEnvelope(Func<ISeed<ValueTuple>, ISection<TOutcome, TOutcome>> startAsSection) : this(
        new AsUseCase<ValueTuple, TOutcome>(startAsSection)
    )
    { }

    /// <summary>Use case with a chain that the given function builds again for each attempt.</summary>
    public UseCaseEnvelope(Func<ISeed<ValueTuple>, IEnumerable<ISeed<Attempt<TOutcome>>>> startAsAttempts) : this(
        new AsUseCase<ValueTuple, TOutcome>(startAsAttempts)
    )
    { }

    public Task<TOutcome> Outcome(ISeed<ValueTuple> wish, CancellationToken cancel = default) =>
        inner.Outcome(wish, cancel);

    public static implicit operator Func<CancellationToken, Task<TOutcome>>(UseCaseEnvelope<TOutcome> useCase) =>
        cancel => useCase.Yield(cancel);
}
