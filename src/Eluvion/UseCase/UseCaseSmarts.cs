using Eluvion.Seed;

namespace Eluvion.UseCase;

/// <summary>Extension methods on a use case.</summary>
public static partial class UseCaseSmarts
{
    /// <summary>Outcome of this use case for the given wish.</summary>
    // A caller asks for the outcome here, at the edge, so this smart runs what it extends.
#pragma warning disable SNIP1025_InstantiatingSmart
    public static Task<TOutcome> Yield<TWish, TOutcome>(
        this IUseCase<TWish, TOutcome> useCase, TWish wish, CancellationToken cancel = default
    ) =>
        useCase.Outcome(wish.AsSeed(), cancel);

    /// <summary>Outcome of this use case without a wish.</summary>
    public static Task<TOutcome> Yield<TOutcome>(
        this IUseCase<ValueTuple, TOutcome> useCase, CancellationToken cancel = default
    ) =>
        useCase.Yield(new ValueTuple(), cancel);
#pragma warning restore SNIP1025_InstantiatingSmart
}
