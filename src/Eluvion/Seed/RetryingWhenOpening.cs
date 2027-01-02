using Eluvion.Opening;
using Eluvion.Watch;
using Tonga;

namespace Eluvion.Seed;

/// <summary>Chain to open on a seed, built and run up to the given number of times while its outcome is outdated.</summary>
public sealed class RetryingWhenOpening<T, TOutcome>(
    Func<TOutcome, bool> outdated, int attempts, Func<ISeed<T>, ISeed<TOutcome>> seedAsChain
) : OpeningEnvelope<ISeed<T>, ISeed<TOutcome>>((origin, extending) =>
    new ExtendedSeed<TOutcome>(
        new AsSeed<TOutcome>(async cancel =>
        {
            var seed =
                new ExtendedSeed<T>(
                    new AsSeed<T>(
                        await origin.Yield(cancel)
                    ),
                    extending
                );
            var outcome = await seedAsChain(seed)
                .Yield(cancel);
            for (var attempt = 1; attempt < attempts && outdated(outcome); attempt++)
            {
                cancel.ThrowIfCancellationRequested();
                outcome = await seedAsChain(seed)
                    .Yield(cancel);
            }
            return outcome;
        }),
        extending
    )
)
{
    /// <summary>Chain that ends in a section, built and run up to the given number of times while its outcome is outdated.</summary>
    public RetryingWhenOpening(
        Func<TOutcome, bool> outdated, int attempts, Func<ISeed<T>, ISection<TOutcome, TOutcome>> seedAsSection
    ) : this(
        outdated,
        attempts,
        seed =>
            seedAsSection(seed)
                .Settled()
    )
    { }
}

public static partial class SeedSmarts
{
    /// <summary>This seed, followed by a chain that is built and run up to the given number of times while its outcome is outdated.</summary>
    public static ISeed<TOutcome> RetryingWhen<T, TOutcome>(
        this ISeed<T> origin, Func<TOutcome, bool> outdated, int attempts, Func<ISeed<T>, ISeed<TOutcome>> seedAsChain
    ) =>
        origin.Opened(new RetryingWhenOpening<T, TOutcome>(outdated, attempts, seedAsChain));

    /// <summary>This seed, followed by a chain that ends in a section and runs up to the given number of times while its outcome is outdated.</summary>
    public static ISeed<TOutcome> RetryingWhen<T, TOutcome>(
        this ISeed<T> origin, Func<TOutcome, bool> outdated, int attempts, Func<ISeed<T>, ISection<TOutcome, TOutcome>> seedAsSection
    ) =>
        origin.Opened(new RetryingWhenOpening<T, TOutcome>(outdated, attempts, seedAsSection));
}
