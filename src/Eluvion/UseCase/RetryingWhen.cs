using Tonga;

namespace Eluvion.UseCase;

/// <summary>Use case that runs again while its outcome is outdated, up to the given number of times.</summary>
public sealed class RetryingWhen<TWish, TOutcome>(
    IUseCase<TWish, TOutcome> useCase, Func<TOutcome, bool> outdated, int attempts
) : UseCaseEnvelope<TWish, TOutcome>(seed =>
    seed.Opened(new RetryingWhenOpening<TWish, TOutcome>(useCase, outdated, attempts))
)
{ }

public static partial class UseCaseSmarts
{
    /// <summary>This use case, run up to the given number of times while its outcome is outdated.</summary>
    public static IUseCase<TWish, TOutcome> RetryingWhen<TWish, TOutcome>(
        this IUseCase<TWish, TOutcome> useCase, Func<TOutcome, bool> outdated, int attempts
    ) =>
        new RetryingWhen<TWish, TOutcome>(useCase, outdated, attempts);
}
