using System.Runtime.CompilerServices;
using Eluvion.Craft;
using Eluvion.Trigger;

namespace Eluvion.Effect;

/// <summary>Extension methods on an effect: steps written as functions, and a branch.</summary>
public static partial class EffectSmarts
{
    /// <summary>This effect, followed by an action.</summary>
    public static IEffect<TInput> Trigger<TInput>(
        this IEffect<TInput> origin,
        Action act
    ) =>
        origin.Trigger(new AsTrigger(act));

    /// <summary>This effect, followed by an async action.</summary>
    public static IEffect<TInput> Trigger<TInput>(
        this IEffect<TInput> origin,
        Func<Task> act
    ) =>
        origin.Trigger(new AsTrigger(act));

    /// <summary>This effect, followed by a cancellable async action.</summary>
    [OverloadResolutionPriority(1)]
    public static IEffect<TInput> Trigger<TInput>(
        this IEffect<TInput> origin,
        Func<CancellationToken, Task> act
    ) =>
        origin.Trigger(new AsTrigger(act));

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

    /// <summary>Craft that applies this effect to its input before a function transforms it.</summary>
    public static ICraft<TInput, TCrafted> Craft<TInput, TCrafted>(
        this IEffect<TInput> origin,
        Func<TInput, TCrafted> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<TInput, TCrafted>(valueAsCrafted));

    /// <summary>Craft that applies this effect to its input before an async function transforms it.</summary>
    public static ICraft<TInput, TCrafted> Craft<TInput, TCrafted>(
        this IEffect<TInput> origin,
        Func<TInput, Task<TCrafted>> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<TInput, TCrafted>(valueAsCrafted));

    /// <summary>Craft that applies this effect to its input before a cancellable async function transforms it.</summary>
    [OverloadResolutionPriority(1)]
    public static ICraft<TInput, TCrafted> Craft<TInput, TCrafted>(
        this IEffect<TInput> origin,
        Func<TInput, CancellationToken, Task<TCrafted>> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<TInput, TCrafted>(valueAsCrafted));

    /// <summary>This effect, followed by one of two effects on the same input, chosen by the condition at every yield.</summary>
    public static IEffect<TInput> Branch<TInput>(
        this IEffect<TInput> origin, Func<bool> condition, IEffect<TInput> onTrue, IEffect<TInput> onFalse
    ) =>
        origin.Effect(new BranchAsEffect<TInput>(condition, onTrue, onFalse));

    /// <summary>This effect, with its input then transformed by one of two crafts, chosen by the condition at every yield.</summary>
    public static ICraft<TInput, TCrafted> Branch<TInput, TCrafted>(
        this IEffect<TInput> origin,
        Func<bool> condition,
        ICraft<TInput, TCrafted> onTrue,
        ICraft<TInput, TCrafted> onFalse
    ) =>
        origin.Craft(new BranchAsCraft<TInput, TCrafted>(condition, onTrue, onFalse));

    /// <summary>This effect, followed by one of two triggers, chosen by the condition at every yield.</summary>
    public static IEffect<TInput> Branch<TInput>(
        this IEffect<TInput> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        origin.Trigger(new BranchAsTrigger(condition, onTrue, onFalse));
}
