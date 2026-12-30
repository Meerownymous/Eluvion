using Eluvion.Seed;
using Tonga;

namespace Eluvion.UseCase;

/// <summary>Use case with a chain that the given function builds on the seed of the wish.</summary>
public abstract class UseCaseEnvelope<TWish, TOutcome>(Func<ISeed<TWish>, ISeed<TOutcome>> seedAsChain)
    : IUseCase<TWish, TOutcome>
{
    /// <summary>Use case with a chain that ends in the section the given function builds, and finishes it.</summary>
    public UseCaseEnvelope(Func<ISeed<TWish>, ISection<TOutcome, TOutcome>> seedAsSection) : this(seed =>
        seedAsSection(seed)
            .Settled()
    )
    { }

    public Task<TOutcome> Outcome(ISeed<TWish> wish) =>
        seedAsChain(wish)
            .Yield();
}
