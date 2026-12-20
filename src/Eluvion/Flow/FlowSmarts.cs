using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Trigger;

namespace Eluvion.Flow;

/// <summary>Extension methods on a flow: steps written as functions, a branch and a selection.</summary>
public static partial class FlowSmarts
{
    /// <summary>This flow with an action fired after every spawned value.</summary>
    public static IFlow<T> Trigger<T>(
        this IFlow<T> origin, Action deed
    ) =>
        origin.Trigger(
            new AsTrigger(deed)
        );

    /// <summary>This flow with an async action fired after every spawned value.</summary>
    public static IFlow<T> Trigger<T>(
        this IFlow<T> origin, Func<Task> deed
    ) =>
        origin.Trigger(
            new AsTrigger(deed)
        );

    /// <summary>This flow with an action applied to every spawned value.</summary>
    public static IFlow<T> Effect<T>(
        this IFlow<T> origin, Action<T> valueAsDeed
    ) =>
        origin.Effect(
            new AsEffect<T>(valueAsDeed)
        );

    /// <summary>This flow with an async function applied to every spawned value.</summary>
    public static IFlow<T> Effect<T>(
        this IFlow<T> origin, Func<T, Task> valueAsDeed
    ) =>
        origin.Effect(
            new AsEffect<T>(valueAsDeed)
        );

    /// <summary>This flow with every spawned value crafted by a function.</summary>
    public static IFlow<TSpawned> Craft<T, TSpawned>(
        this IFlow<T> origin, Func<T, TSpawned> valueAsCrafted
    ) =>
        origin.Craft(
            new AsCraft<T, TSpawned>(valueAsCrafted)
        );

    /// <summary>This flow with every spawned value crafted by an async function.</summary>
    public static IFlow<TSpawned> Craft<T, TSpawned>(
        this IFlow<T> origin, Func<T, Task<TSpawned>> valueAsCrafted
    ) =>
        origin.Craft(
            new AsCraft<T, TSpawned>(valueAsCrafted)
        );

    /// <summary>This flow with one of two reactions acting on every spawned value, the one the condition picks — it is asked anew for every value.</summary>
    public static IFlow<T> Branch<T>(
        this IFlow<T> origin, Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse
    ) =>
        origin.Effect(
            new EffectBranch<T>(condition, onTrue, onFalse)
        );

    /// <summary>This flow with every spawned value crafted by one of two crafts, the one the condition picks — it is asked anew for every value.</summary>
    public static IFlow<TSpawned> Branch<T, TSpawned>(
        this IFlow<T> origin,
        Func<bool> condition,
        ICraft<T, TSpawned> onTrue,
        ICraft<T, TSpawned> onFalse
    ) =>
        origin.Craft(
            new CraftBranch<T, TSpawned>(condition, onTrue, onFalse)
        );

    /// <summary>This flow with one of two triggers fired after every spawned value, the one the condition picks — it is asked anew for every value.</summary>
    public static IFlow<T> Branch<T>(
        this IFlow<T> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        origin.Trigger(
            new TriggerBranch(condition, onTrue, onFalse)
        );
}
