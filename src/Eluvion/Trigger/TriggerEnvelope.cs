using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Watch;

namespace Eluvion.Trigger;

/// <summary>A trigger delegating to the given trigger.</summary>
public abstract class TriggerEnvelope(ITrigger origin) : ITrigger
{
    /// <summary>A trigger delegating to the given synchronous action.</summary>
    public TriggerEnvelope(Action act) : this(
        new AsTrigger(act)
    )
    { }

    /// <summary>A trigger delegating to the given async action.</summary>
    public TriggerEnvelope(Func<Task> act) : this(
        new AsTrigger(act)
    )
    { }

    public Task Fire() => Watching.Fired(this, origin.Fire);

    public ITrigger Trigger(ITrigger trigger) => new TriggerLink(this, trigger);

    public IEffect<TIn> Effect<TIn>(IEffect<TIn> effect) =>
        new EffectLink<TIn>(
            new AsEffect<TIn>(_ => Fire()),
            effect
        );

    public ICraft<TIn, TOut> Craft<TIn, TOut>(ICraft<TIn, TOut> craft) =>
        new Triggered<TIn, TOut>(this, craft);
}