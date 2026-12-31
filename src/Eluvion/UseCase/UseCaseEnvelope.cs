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

    public async Task<TOutcome> Outcome(ISeed<TWish> wish, CancellationToken cancel = default)
    {
        try
        {
            var outcome = await seedAsChain(wish)
                .Yield(cancel);
            cancel.ThrowIfCancellationRequested();
            return outcome;
        }
        catch (Exception failure) when (failure is not OperationCanceledException && cancel.IsCancellationRequested)
        {
            throw new OperationCanceledException("The run was cancelled.", failure, cancel);
        }
    }
}
