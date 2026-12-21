using Eluvion.Seed;

namespace Eluvion.UseCase;

/// <summary>The smarts of a use case.</summary>
public static class UseCaseSmarts
{
    /// <summary>The outcome of this use case for the given wish.</summary>
    public static Task<TOutcome> Yield<TWish, TOutcome>(this IUseCase<TWish, TOutcome> useCase, TWish wish) =>
        useCase.Outcome(
            wish.AsSeed()
        );
}
