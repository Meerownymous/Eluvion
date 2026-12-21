namespace Eluvion;

/// <summary>A use case, one chain from the seed that starts it to the outcome it ends in.</summary>
public interface IUseCase<TOutcome>
{
    /// <summary>The outcome this use case ends in.</summary>
    Task<TOutcome> Yield();
}
