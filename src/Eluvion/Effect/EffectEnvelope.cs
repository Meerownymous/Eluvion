using Eluvion.Craft;
using Eluvion.Watch;

namespace Eluvion.Effect;

/// <summary>An effect delegating to another one.</summary>
public abstract class EffectEnvelope<TIn>(IEffect<TIn> inner) : IEffect<TIn>
{
    /// <summary>An effect delegating to the given async function.</summary>
    public EffectEnvelope(Func<TIn, Task> valueAsDeed) : this(
        new AsEffect<TIn>(async value => await valueAsDeed(value))
    )
    { }

    /// <summary>An effect delegating to the given synchronous action.</summary>
    public EffectEnvelope(Action<TIn> valueAsDeed) : this(
        new AsEffect<TIn>(value =>
        {
            valueAsDeed(value);
            return Task.CompletedTask;
        })
    )
    { }

    public Task Act(TIn value) => Watching.Acted(this, value, () => inner.Act(value));

    public IEffect<TIn> Trigger(ITrigger trigger) =>
        new EffectLink<TIn>(
            this,
            new AsEffect<TIn>(async _ => await trigger.Fire())
        );

    public IEffect<TIn> Effect(IEffect<TIn> effect) => new EffectLink<TIn>(this, effect);

    public ICraft<TIn, TOut> Craft<TOut>(ICraft<TIn, TOut> craft) =>
        new Effected<TIn, TOut>(this, craft);
}
