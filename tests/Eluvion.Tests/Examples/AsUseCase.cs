using Eluvion.UseCase;
using Tonga;

namespace Eluvion.Tests.Examples;

/// <summary>Use case made of a function that builds its chain.</summary>
public sealed class AsUseCase<TWish, TOutcome>(Func<ISeed<TWish>, ISeed<TOutcome>> seedAsChain)
    : UseCaseEnvelope<TWish, TOutcome>(seedAsChain)
{ }
