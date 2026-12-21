using Eluvion.Seed;
using Eluvion.UseCase;

namespace Eluvion.Extend;

/// <summary>A use case whose chain hands each of its steps through the given extending.</summary>
public sealed class ExtendedUseCase<TWish, TOutcome>(IUseCase<TWish, TOutcome> origin, IExtending extending)
    : UseCaseEnvelope<TWish, TOutcome>(seed =>
        new AsSeed<TOutcome>(() =>
            origin.Outcome(
                new ExtendedSeed<TWish>(seed, extending)
            )
        )
    )
{ }

/// <summary>The smarts that extend a use case.</summary>
public static class ExtendSmarts
{
    /// <summary>This use case with each step of its chain handed through the given extending.</summary>
    public static IUseCase<TWish, TOutcome> Extended<TWish, TOutcome>(
        this IUseCase<TWish, TOutcome> useCase, IExtending extending
    ) =>
        new ExtendedUseCase<TWish, TOutcome>(useCase, extending);
}
