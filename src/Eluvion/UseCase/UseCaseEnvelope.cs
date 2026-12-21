using Eluvion.Seed;
using Eluvion.Watch;

namespace Eluvion.UseCase;

/// <summary>A use case delegating to the chain the given function gives.</summary>
public abstract class UseCaseEnvelope<TOutcome>(Func<ISeed<TOutcome>> chain) : IUseCase<TOutcome>
{
    /// <summary>A use case delegating to the given chain.</summary>
    public UseCaseEnvelope(ISeed<TOutcome> chain) : this(() => chain)
    { }

    /// <summary>A use case delegating to the given section, finished here, its value being the outcome already.</summary>
    public UseCaseEnvelope(ISection<TOutcome, TOutcome> section) : this(section.Settled())
    { }

    public Task<TOutcome> Yield() => Watching.Yielded(
        this,
        () =>
            chain()
                .Yield()
    );
}
