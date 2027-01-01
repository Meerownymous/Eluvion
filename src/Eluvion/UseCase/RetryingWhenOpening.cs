using Eluvion.Opening;
using Eluvion.Seed;
using Eluvion.Watch;

namespace Eluvion.UseCase;

/// <summary>Use case to open on the seed of its wish, run up to the given number of times while its outcome is outdated.</summary>
public sealed class RetryingWhenOpening<TWish, TOutcome>(
    IUseCase<TWish, TOutcome> useCase, Func<TOutcome, bool> outdated, int attempts
) : OpeningEnvelope<ISeed<TWish>, ISeed<TOutcome>>((origin, extending) =>
    new ExtendedSeed<TOutcome>(
        new AsSeed<TOutcome>(async cancel =>
        {
            var wish =
                new ExtendedSeed<TWish>(
                    new AsSeed<TWish>(
                        await origin.Yield(cancel)
                    ),
                    extending
                );
            var outcome = await useCase.Outcome(wish, cancel);
            for (var attempt = 1; attempt < attempts && outdated(outcome); attempt++)
            {
                cancel.ThrowIfCancellationRequested();
                outcome = await useCase.Outcome(wish, cancel);
            }
            return outcome;
        }),
        extending
    )
);
