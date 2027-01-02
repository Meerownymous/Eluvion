using Eluvion.Seed;
using Eluvion.UseCase;

namespace Eluvion.Tests.Examples;

/// <summary>Use case made of a function that builds its chain.</summary>
public sealed class AsUseCase<TWish, TOutcome> : UseCaseEnvelope<TWish, TOutcome>
{
    /// <summary>Use case made of a function that builds its chain.</summary>
    public AsUseCase(Func<ISeed<TWish>, ISeed<TOutcome>> seedAsChain) : base(seedAsChain)
    { }

    /// <summary>Use case made of a function that builds its chain again for each attempt.</summary>
    public AsUseCase(Func<ISeed<TWish>, IEnumerable<ISeed<Attempt<TOutcome>>>> seedAsAttempts) : base(seedAsAttempts)
    { }
}
