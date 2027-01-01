using Eluvion.Seed;
using Eluvion.UseCase;
using Eluvion.Watch;

namespace Eluvion.Pictures;

/// <summary>Use case whose run is kept as a picture by the recording, with each step of its chain and its own outcome last.</summary>
public sealed class PicturedUseCase<TWish, TOutcome>(IUseCase<TWish, TOutcome> origin, IRecording recording)
    : UseCaseEnvelope<TWish, TOutcome>(RecordedUseCase(origin, $"{origin}", recording))
{
    private static Func<ISeed<TWish>, ISeed<TOutcome>> RecordedUseCase(
        IUseCase<TWish, TOutcome> origin, string useCase, IRecording recording
    ) =>
        seed =>
            new AsSeed<TOutcome>(cancel =>
                Outcome(
                    origin.Extended(new RecordedSteps(recording)),
                    useCase,
                    recording,
                    seed,
                    cancel
                )
            );

    private static async Task<TOutcome> Outcome(
        IUseCase<TWish, TOutcome> recorded, string useCase, IRecording recording, ISeed<TWish> wish, CancellationToken cancel
    )
    {
        TOutcome outcome;
        try
        {
            outcome = await recorded.Outcome(wish, cancel);
        }
        catch (Exception cause)
        {
            await recording.Record(new Passage(useCase, Deed.Threw, cause));
            throw;
        }
        await recording.Record(
            new Passage(
                useCase,
                Deed.Yielded,
                new Boxed<TOutcome>(outcome)
                    .Value()
            )
        );
        return outcome;
    }
}

/// <summary>Extension methods that picture a use case.</summary>
public static partial class PicturedSmarts
{
    /// <summary>This use case, pictured with this title in the folder that ELUVION_PICTURES names.</summary>
    public static IUseCase<TWish, TOutcome> Pictured<TWish, TOutcome>(this IUseCase<TWish, TOutcome> useCase, string title) =>
        new PicturedUseCase<TWish, TOutcome>(useCase, new PictureRecording(title));

    /// <summary>This use case, with its run kept as a picture by the recording.</summary>
    public static IUseCase<TWish, TOutcome> Pictured<TWish, TOutcome>(
        this IUseCase<TWish, TOutcome> useCase, IRecording recording
    ) =>
        new PicturedUseCase<TWish, TOutcome>(useCase, recording);
}
