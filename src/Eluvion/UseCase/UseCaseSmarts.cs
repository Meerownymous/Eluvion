using Eluvion.Seed;

namespace Eluvion.UseCase;

/// <summary>The smarts of a use case.</summary>
public static class UseCaseSmarts
{
    /// <summary>The outcome of this use case for the given wish.</summary>
    // The edge where a caller asks for the outcome, so this smart runs what it extends.
#pragma warning disable STRICT1025
    public static Task<TOutcome> Yield<TWish, TOutcome>(this IUseCase<TWish, TOutcome> useCase, TWish wish) =>
        useCase.Outcome(wish.AsSeed());
#pragma warning restore STRICT1025
}
