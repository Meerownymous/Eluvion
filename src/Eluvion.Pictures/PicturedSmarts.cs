using Eluvion.Watch;

namespace Eluvion.Pictures;

/// <summary>The smarts that picture a use case.</summary>
public static class PicturedSmarts
{
    /// <summary>This use case, pictured under the given title into the folder that ELUVION_PICTURES names.</summary>
    public static IUseCase<TWish, TOutcome> Pictured<TWish, TOutcome>(this IUseCase<TWish, TOutcome> useCase, string title) =>
        useCase.Watched(
            new PictureRecording(title)
        );
}
