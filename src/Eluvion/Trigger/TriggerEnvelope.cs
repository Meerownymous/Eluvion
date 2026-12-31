using System.Runtime.CompilerServices;
using Eluvion.Craft;
using Eluvion.Effect;

namespace Eluvion.Trigger;

/// <summary>Trigger that behaves like the given one.</summary>
public abstract class TriggerEnvelope(ITrigger inner) : ITrigger
{
    /// <summary>Trigger made of a synchronous action.</summary>
    public TriggerEnvelope(Action act) : this(new AsTrigger(act))
    { }

    /// <summary>Trigger made of an async action.</summary>
    public TriggerEnvelope(Func<Task> act) : this(new AsTrigger(act))
    { }

    /// <summary>Trigger made of a cancellable async action.</summary>
    [OverloadResolutionPriority(1)]
    public TriggerEnvelope(Func<CancellationToken, Task> act) : this(new AsTrigger(act))
    { }

    public Task Fire(CancellationToken cancel = default) => inner.Fire(cancel);

    public ITrigger Trigger(ITrigger trigger) => new TriggerLink(this, trigger);

    public IEffect<TIn> Effect<TIn>(IEffect<TIn> effect) =>
        new EffectLink<TIn>(new AsEffect<TIn>(this), effect);

    public ICraft<TIn, TOut> Craft<TIn, TOut>(ICraft<TIn, TOut> craft) =>
        new Triggered<TIn, TOut>(this, craft);
}