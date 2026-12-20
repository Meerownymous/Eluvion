using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Watch;

namespace Eluvion.Trigger;

/// <summary>A trigger delegating to another one.</summary>
public abstract class TriggerEnvelope(ITrigger inner) : ITrigger
{
    /// <summary>A trigger delegating to the given synchronous action.</summary>
    public TriggerEnvelope(Action deed) : this(
        new AsTrigger(deed)
    )
    { }

    /// <summary>A trigger delegating to the given async action.</summary>
    public TriggerEnvelope(Func<Task> deed) : this(
        new AsTrigger(deed)
    )
    { }

    public Task Fire() => Watching.Fired(this, inner.Fire);

    public ITrigger Trigger(ITrigger trigger) => new TriggerLink(this, trigger);

    public IEffect<TIn> Effect<TIn>(IEffect<TIn> effect) =>
        new EffectLink<TIn>(
            new AsEffect<TIn>(_ => Fire()),
            effect
        );

    public ICraft<TIn, TOut> Craft<TIn, TOut>(ICraft<TIn, TOut> craft) =>
        new Triggered<TIn, TOut>(this, craft);
}