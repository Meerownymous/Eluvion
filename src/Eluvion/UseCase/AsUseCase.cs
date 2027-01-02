using Eluvion.Seed;

namespace Eluvion.UseCase;

/// <summary>Use case made of a function that builds its chain.</summary>
public sealed class AsUseCase<TWish, TOutcome> : UseCaseEnvelope<TWish, TOutcome>
{
    /// <summary>Use case made of a function that builds its chain.</summary>
    public AsUseCase(Func<ISeed<TWish>, ISeed<TOutcome>> seedAsChain) : base(seedAsChain)
    { }

    /// <summary>Use case made of a function that builds the section its chain ends in.</summary>
    public AsUseCase(Func<ISeed<TWish>, ISection<TOutcome, TOutcome>> seedAsSection) : base(seedAsSection)
    { }

    /// <summary>Use case made of a function that builds its chain again for each attempt.</summary>
    public AsUseCase(Func<ISeed<TWish>, IEnumerable<ISeed<Attempt<TOutcome>>>> seedAsAttempts) : base(seedAsAttempts)
    { }
}
