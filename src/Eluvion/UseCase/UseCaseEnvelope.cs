using Eluvion.Seed;
using Tonga;

namespace Eluvion.UseCase;

/// <summary>A use case whose chain the given function writes on the seed of the wish.</summary>
public abstract class UseCaseEnvelope<TWish, TOutcome>(Func<ISeed<TWish>, ISeed<TOutcome>> seedAsChain)
    : IUseCase<TWish, TOutcome>
{
    /// <summary>A use case whose chain ends in the section the given function writes, settled here.</summary>
    public UseCaseEnvelope(Func<ISeed<TWish>, ISection<TOutcome, TOutcome>> seedAsSection) : this(seed =>
        seedAsSection(seed)
            .Settled()
    )
    { }

    public Task<TOutcome> Outcome(ISeed<TWish> wish) =>
        seedAsChain(wish)
            .Yield();
}
