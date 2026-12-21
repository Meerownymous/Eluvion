namespace Eluvion;

/// <summary>A use case, which holds one chain from the wish it is handed to the outcome it ends in.</summary>
public interface IUseCase<TWish, TOutcome>
{
    /// <summary>The outcome the chain of this use case ends in, started by the given seed of the wish.</summary>
    Task<TOutcome> Outcome(ISeed<TWish> wish);
}
