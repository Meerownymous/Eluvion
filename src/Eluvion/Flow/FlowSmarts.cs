using System.Runtime.CompilerServices;
using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Trigger;

namespace Eluvion.Flow;

/// <summary>Extension methods on a flow: steps written as functions, a branch and a selection.</summary>
public static partial class FlowSmarts
{
    /// <summary>This flow with an action fired after every spawned value.</summary>
    public static IFlow<T> Trigger<T>(
        this IFlow<T> origin, Action act
    ) =>
        origin.Trigger(new AsTrigger(act));

    /// <summary>This flow with an async action fired after every spawned value.</summary>
    public static IFlow<T> Trigger<T>(
        this IFlow<T> origin, Func<Task> act
    ) =>
        origin.Trigger(new AsTrigger(act));

    /// <summary>This flow with a cancellable async action fired after every spawned value.</summary>
    [OverloadResolutionPriority(1)]
    public static IFlow<T> Trigger<T>(
        this IFlow<T> origin, Func<CancellationToken, Task> act
    ) =>
        origin.Trigger(new AsTrigger(act));

    /// <summary>This flow with an action applied to every spawned value.</summary>
    public static IFlow<T> Effect<T>(
        this IFlow<T> origin, Action<T> valueAsAct
    ) =>
        origin.Effect(new AsEffect<T>(valueAsAct));

    /// <summary>This flow with an async function applied to every spawned value.</summary>
    public static IFlow<T> Effect<T>(
        this IFlow<T> origin, Func<T, Task> valueAsAct
    ) =>
        origin.Effect(new AsEffect<T>(valueAsAct));

    /// <summary>This flow with a cancellable async function applied to every spawned value.</summary>
    [OverloadResolutionPriority(1)]
    public static IFlow<T> Effect<T>(
        this IFlow<T> origin, Func<T, CancellationToken, Task> valueAsAct
    ) =>
        origin.Effect(new AsEffect<T>(valueAsAct));

    /// <summary>This flow with every spawned value transformed by a function.</summary>
    public static IFlow<TSpawned> Craft<T, TSpawned>(
        this IFlow<T> origin, Func<T, TSpawned> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<T, TSpawned>(valueAsCrafted));

    /// <summary>This flow with every spawned value transformed by an async function.</summary>
    public static IFlow<TSpawned> Craft<T, TSpawned>(
        this IFlow<T> origin, Func<T, Task<TSpawned>> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<T, TSpawned>(valueAsCrafted));

    /// <summary>This flow with every spawned value transformed by a cancellable async function.</summary>
    [OverloadResolutionPriority(1)]
    public static IFlow<TSpawned> Craft<T, TSpawned>(
        this IFlow<T> origin, Func<T, CancellationToken, Task<TSpawned>> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<T, TSpawned>(valueAsCrafted));

    /// <summary>This flow with one of two effects applied to every spawned value, chosen by the condition for each value.</summary>
    public static IFlow<T> Branch<T>(
        this IFlow<T> origin, Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse
    ) =>
        origin.Effect(new BranchAsEffect<T>(condition, onTrue, onFalse));

    /// <summary>This flow with every spawned value transformed by one of two crafts, chosen by the condition for each value.</summary>
    public static IFlow<TSpawned> Branch<T, TSpawned>(
        this IFlow<T> origin,
        Func<bool> condition,
        ICraft<T, TSpawned> onTrue,
        ICraft<T, TSpawned> onFalse
    ) =>
        origin.Craft(new BranchAsCraft<T, TSpawned>(condition, onTrue, onFalse));

    /// <summary>This flow with one of two triggers fired after every spawned value, chosen by the condition for each value.</summary>
    public static IFlow<T> Branch<T>(
        this IFlow<T> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        origin.Trigger(new BranchAsTrigger(condition, onTrue, onFalse));
}
