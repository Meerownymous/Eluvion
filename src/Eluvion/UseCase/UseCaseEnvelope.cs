using Eluvion.Opening;
using Eluvion.Seed;
using Eluvion.Watch;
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

    /// <summary>Use case with a chain that the given function builds again for each attempt.</summary>
    public UseCaseEnvelope(Func<ISeed<TWish>, IEnumerable<ISeed<Attempt<TOutcome>>>> seedAsAttempts) : this(seed =>
        seed.Opened(new AttemptsOpening(seedAsAttempts))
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

    private sealed class AttemptsOpening(Func<ISeed<TWish>, IEnumerable<ISeed<Attempt<TOutcome>>>> seedAsAttempts)
        : OpeningEnvelope<ISeed<TWish>, ISeed<TOutcome>>((origin, extending) =>
            new AsSeed<TOutcome>(async cancel =>
            {
                var wish =
                    new ExtendedSeed<TWish>(
                        new AsSeed<TWish>(
                            await origin.Yield(cancel)
                        ),
                        extending
                    );
                var attempt = await seedAsAttempts(wish)
                    .First()
                    .Yield(cancel);
                for (var done = 1; attempt.IsFollowed; done++)
                {
                    cancel.ThrowIfCancellationRequested();
                    attempt = await seedAsAttempts(wish)
                        .ElementAt(done)
                        .Yield(cancel);
                }
                return attempt.Outcome;
            })
        );
}
