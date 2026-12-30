using Eluvion.Craft;

namespace Eluvion.Effect;

/// <summary>Effect made of an async function.</summary>
public sealed class AsEffect<TIn>(Func<TIn,Task> valueAsAct) : IEffect<TIn>
{
    /// <summary>Effect made of a synchronous action.</summary>
    public AsEffect(Action<TIn> valueAsAct) : this(value =>
    {
        valueAsAct(value);
        return Task.CompletedTask;
    })
    { }

    /// <summary>Effect made of an async action without parameters, which ignores its input.</summary>
    public AsEffect(Func<Task> act) : this(async _ => await act())
    { }

    /// <summary>Effect that calls the given function and ignores both its own input and the result.</summary>
    public AsEffect(Func<TIn> act) : this(_ =>
    {
        act();
        return Task.CompletedTask;
    })
    { }

    /// <summary>Effect that fires the given trigger and ignores its input.</summary>
    public AsEffect(ITrigger trigger) : this(async _ => await trigger.Fire())
    { }

    public async Task Act(TIn value) => await valueAsAct(value);

    public IEffect<TIn> Trigger(ITrigger trigger) =>
        new EffectLink<TIn>(this, new AsEffect<TIn>(trigger));

    public IEffect<TIn> Effect(IEffect<TIn> effect) =>
        new EffectLink<TIn>(this, new AsEffect<TIn>(async value => await effect.Act(value)));

    public ICraft<TIn, TOut> Craft<TOut>(ICraft<TIn, TOut> craft) =>
        new Effected<TIn, TOut>(this, craft);

}

public static partial class EffectSmarts
{
    /// <summary>Effect made of this action.</summary>
    public static IEffect<TIn> AsEffect<TIn>(this Action<TIn> valueAsAct) => new AsEffect<TIn>(valueAsAct);

    /// <summary>Effect made of this async function.</summary>
    public static IEffect<TIn> AsEffect<TIn>(this Func<TIn, Task> valueAsAct) => new AsEffect<TIn>(valueAsAct);
}
