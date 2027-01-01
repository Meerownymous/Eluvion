using System.Runtime.CompilerServices;
using Eluvion.Craft;

namespace Eluvion.Effect;

/// <summary>Effect made of a cancellable async function.</summary>
[method: OverloadResolutionPriority(1)]
public sealed class AsEffect<TIn>(Func<TIn,CancellationToken,Task> valueAsAct) : IEffect<TIn>
{
    /// <summary>Effect made of an async function.</summary>
    public AsEffect(Func<TIn,Task> valueAsAct) : this((value, _) => valueAsAct(value))
    { }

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
    public AsEffect(ITrigger trigger) : this((_, cancel) => trigger.Fire(cancel))
    { }

    public async Task Act(TIn value, CancellationToken cancel = default)
    {
        cancel.ThrowIfCancellationRequested();
        await valueAsAct(value, cancel);
    }

    public IEffect<TIn> Trigger(ITrigger trigger) =>
        new EffectLink<TIn>(this, new AsEffect<TIn>(trigger));

    public IEffect<TIn> Effect(IEffect<TIn> effect) =>
        new EffectLink<TIn>(this, effect);

    public ICraft<TIn, TOut> Craft<TOut>(ICraft<TIn, TOut> craft) =>
        new Effected<TIn, TOut>(this, craft);

}

public static partial class EffectSmarts
{
    /// <summary>Effect made of this action.</summary>
    public static IEffect<TIn> AsEffect<TIn>(this Action<TIn> valueAsAct) => new AsEffect<TIn>(valueAsAct);

    /// <summary>Effect made of this async function.</summary>
    public static IEffect<TIn> AsEffect<TIn>(this Func<TIn, Task> valueAsAct) => new AsEffect<TIn>(valueAsAct);

    /// <summary>Effect made of this cancellable async function.</summary>
    public static IEffect<TIn> AsEffect<TIn>(this Func<TIn, CancellationToken, Task> valueAsAct) =>
        new AsEffect<TIn>(valueAsAct);

    /// <summary>This effect, followed by an action on the same input.</summary>
    public static IEffect<TInput> Effect<TInput>(
        this IEffect<TInput> origin,
        Action<TInput> valueAsAct
    ) =>
        origin.Effect(new AsEffect<TInput>(valueAsAct));

    /// <summary>This effect, followed by an async function on the same input.</summary>
    public static IEffect<TInput> Effect<TInput>(
        this IEffect<TInput> origin,
        Func<TInput, Task> valueAsAct
    ) =>
        origin.Effect(new AsEffect<TInput>(valueAsAct));

    /// <summary>This effect, followed by a cancellable async function on the same input.</summary>
    [OverloadResolutionPriority(1)]
    public static IEffect<TInput> Effect<TInput>(
        this IEffect<TInput> origin,
        Func<TInput, CancellationToken, Task> valueAsAct
    ) =>
        origin.Effect(new AsEffect<TInput>(valueAsAct));
}
