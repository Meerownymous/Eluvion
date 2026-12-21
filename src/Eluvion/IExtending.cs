namespace Eluvion;

/// <summary>What a chain does to each step it is handed, such as recording it, before the step joins the chain.</summary>
public interface IExtending
{
    /// <summary>The given craft as this extending hands it to the chain.</summary>
    ICraft<TIn, TOut> Extended<TIn, TOut>(ICraft<TIn, TOut> craft);

    /// <summary>The given effect as this extending hands it to the chain.</summary>
    IEffect<T> Extended<T>(IEffect<T> effect);

    /// <summary>The given trigger as this extending hands it to the chain.</summary>
    ITrigger Extended(ITrigger trigger);

    /// <summary>The given flow as this extending hands it to the chain.</summary>
    IFlow<T> Extended<T>(IFlow<T> flow);
}
