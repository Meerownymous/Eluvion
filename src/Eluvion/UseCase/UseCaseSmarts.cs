using Eluvion.Seed;

namespace Eluvion.UseCase;

/// <summary>The smarts of a use case.</summary>
public static class UseCaseSmarts
{
    /// <summary>The outcome of this use case for the given wish.</summary>
    // The edge where a caller asks for the outcome, so this smart runs what it extends.
#pragma warning disable SNIP1025_InstantiatingSmart
    public static Task<TOutcome> Yield<TWish, TOutcome>(this IUseCase<TWish, TOutcome> useCase, TWish wish) =>
        useCase.Outcome(wish.AsSeed());
#pragma warning restore SNIP1025_InstantiatingSmart
}
