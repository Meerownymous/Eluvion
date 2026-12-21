using Eluvion.Seed;
using Eluvion.UseCase;

namespace Eluvion.Watch;

/// <summary>A use case whose chain is watched, its own outcome and each passage of its steps kept by the given recording.</summary>
public sealed class WatchedUseCase<TWish, TOutcome>(IUseCase<TWish, TOutcome> origin, IRecording recording)
    : UseCaseEnvelope<TWish, TOutcome>(seed =>
        new AsSeed<TOutcome>(() =>
            Recorded(
                origin,
                recording,
                new WatchedSeed<TWish>(seed, recording)
            )
        )
    )
{
    // the outcome of the use case, kept as its own passage where it yields or throws
    private static async Task<TOutcome> Recorded(
        IUseCase<TWish, TOutcome> origin, IRecording recording, ISeed<TWish> wish
    )
    {
        TOutcome outcome;
        try
        {
            outcome = await origin.Outcome(wish);
        }
        catch (Exception cause)
        {
            await recording.Record(
                new Passage(origin.GetType(), Deed.Threw, cause)
            );
            throw;
        }
        await recording.Record(
            new Passage(
                origin.GetType(),
                Deed.Yielded,
                Boxed(outcome)
            )
        );
        return outcome;
    }

    // the compiler holds a value of an open type possibly null; a passage keeps an empty text in its place
    private static object Boxed(TOutcome value) => value is { } some ? some : string.Empty;
}

/// <summary>The smarts of a watched run.</summary>
public static class WatchSmarts
{
    /// <summary>This use case watched, its outcome and each passage of its chain kept by the given recording.</summary>
    public static IUseCase<TWish, TOutcome> Watched<TWish, TOutcome>(
        this IUseCase<TWish, TOutcome> useCase, IRecording recording
    ) =>
        new WatchedUseCase<TWish, TOutcome>(useCase, recording);
}
