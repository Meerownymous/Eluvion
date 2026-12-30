namespace Eluvion.Watch;

/// <summary>Extending that leaves every step as it is.</summary>
public sealed class Unextending : IExtending
{
    public ICraft<TIn, TOut> Extended<TIn, TOut>(ICraft<TIn, TOut> craft) => craft;

    public IEffect<T> Extended<T>(IEffect<T> effect) => effect;

    public ITrigger Extended(ITrigger trigger) => trigger;

    public IFlow<T> Extended<T>(IFlow<T> flow) => flow;
}
