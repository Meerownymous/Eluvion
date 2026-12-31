using Eluvion.Seed;
using Eluvion.UseCase;
using Tonga;

namespace Eluvion.Watch;

/// <summary>Use case that passes each step of its chain through the given extending.</summary>
public sealed class ExtendedUseCase<TWish, TOutcome>(IUseCase<TWish, TOutcome> origin, IExtending extending)
    : UseCaseEnvelope<TWish, TOutcome>(seed =>
        new AsSeed<TOutcome>(cancel =>
            origin.Outcome(new ExtendedSeed<TWish>(seed, extending), cancel)
        )
    )
{ }

/// <summary>Extension methods that extend a use case.</summary>
public static class ExtendSmarts
{
    /// <summary>This use case, with each step of its chain passed through the given extending.</summary>
    public static IUseCase<TWish, TOutcome> Extended<TWish, TOutcome>(
        this IUseCase<TWish, TOutcome> useCase, IExtending extending
    ) =>
        new ExtendedUseCase<TWish, TOutcome>(useCase, extending);
}
