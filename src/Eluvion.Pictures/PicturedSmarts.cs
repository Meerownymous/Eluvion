using Eluvion.Watch;

namespace Eluvion.Pictures;

/// <summary>Extension methods that picture a use case.</summary>
public static class PicturedSmarts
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
