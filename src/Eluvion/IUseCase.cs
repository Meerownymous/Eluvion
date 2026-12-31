namespace Eluvion;

/// <summary>Use case with one chain that leads from a wish to an outcome.</summary>
public interface IUseCase<TWish, TOutcome>
{
    /// <summary>Outcome of this use case, with its chain started by the given seed of the wish.</summary>
    Task<TOutcome> Outcome(ISeed<TWish> wish, CancellationToken cancel = default);
}
