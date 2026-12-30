using Eluvion.Craft;

namespace Eluvion.Effect;

/// <summary>Effect that behaves like the given one.</summary>
public abstract class EffectEnvelope<TIn>(IEffect<TIn> inner) : IEffect<TIn>
{
    /// <summary>Effect made of an async function.</summary>
    public EffectEnvelope(Func<TIn, Task> valueAsAct) : this(new AsEffect<TIn>(async value => await valueAsAct(value)))
    { }

    /// <summary>Effect made of a synchronous action.</summary>
    public EffectEnvelope(Action<TIn> valueAsAct) : this(
        new AsEffect<TIn>(value =>
        {
            valueAsAct(value);
            return Task.CompletedTask;
        })
    )
    { }

    public Task Act(TIn value) => inner.Act(value);

    public IEffect<TIn> Trigger(ITrigger trigger) =>
        new EffectLink<TIn>(this, new AsEffect<TIn>(async _ => await trigger.Fire()));

    public IEffect<TIn> Effect(IEffect<TIn> effect) => new EffectLink<TIn>(this, effect);

    public ICraft<TIn, TOut> Craft<TOut>(ICraft<TIn, TOut> craft) =>
        new Effected<TIn, TOut>(this, craft);
}
