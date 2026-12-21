using Eluvion.Extend;
using Eluvion.Seed;
using Eluvion.UseCase;

namespace Eluvion.Pictures;

/// <summary>A use case whose run the given recording keeps as a picture: each step of its chain, and its own outcome last.</summary>
public sealed class PicturedUseCase<TWish, TOutcome>(IUseCase<TWish, TOutcome> origin, IRecording recording)
    : UseCaseEnvelope<TWish, TOutcome>(
        Pictured(
            origin,
            origin.GetType(),
            recording
        )
    )
{
    // the chain that runs the use case with each of its steps recorded, then keeps what the use case yielded or threw
    private static Func<ISeed<TWish>, ISeed<TOutcome>> Pictured(
        IUseCase<TWish, TOutcome> origin, Type useCase, IRecording recording
    ) =>
        seed =>
            new AsSeed<TOutcome>(() =>
                Outcome(
                    origin.Extended(
                        new RecordedSteps(recording)
                    ),
                    useCase,
                    recording,
                    seed
                )
            );

    private static async Task<TOutcome> Outcome(
        IUseCase<TWish, TOutcome> recorded, Type useCase, IRecording recording, ISeed<TWish> wish
    )
    {
        TOutcome outcome;
        try
        {
            outcome = await recorded.Outcome(wish);
        }
        catch (Exception cause)
        {
            await recording.Record(
                new Passage(useCase, Deed.Threw, cause)
            );
            throw;
        }
        await recording.Record(
            new Passage(
                useCase,
                Deed.Yielded,
                new BoxedScalar<TOutcome>(outcome)
                    .Value()
            )
        );
        return outcome;
    }
}
