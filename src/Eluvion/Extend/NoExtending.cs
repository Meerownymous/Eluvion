namespace Eluvion.Extend;

/// <summary>An extending that hands every step to the chain as it is, for a run that nothing extends.</summary>
public sealed class NoExtending : IExtending
{
    public ICraft<TIn, TOut> Extended<TIn, TOut>(ICraft<TIn, TOut> craft) => craft;

    public IEffect<T> Extended<T>(IEffect<T> effect) => effect;

    public ITrigger Extended(ITrigger trigger) => trigger;

    public IFlow<T> Extended<T>(IFlow<T> flow) => flow;
}
