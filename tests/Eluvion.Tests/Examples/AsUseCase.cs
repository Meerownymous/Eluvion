using Eluvion.UseCase;
using Tonga;

namespace Eluvion.Tests.Examples;

/// <summary>A use case whose chain the given function writes, for a test to write it in place.</summary>
public sealed class AsUseCase<TWish, TOutcome>(Func<ISeed<TWish>, ISeed<TOutcome>> seedAsChain)
    : UseCaseEnvelope<TWish, TOutcome>(seedAsChain)
{ }
