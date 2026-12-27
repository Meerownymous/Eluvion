namespace Eluvion.Flow;

/// <summary>Extension methods on a flow: steps written as functions, a branch and a selection.</summary>
public static partial class FlowSmarts
{
    /// <summary>This flow with an action fired after every spawned value.</summary>
    public static IFlow<T> Trigger<T>(
        this IFlow<T> origin, Action act
    ) =>
        new TriggerFlow<T>(origin, act);

    /// <summary>This flow with an async action fired after every spawned value.</summary>
    public static IFlow<T> Trigger<T>(
        this IFlow<T> origin, Func<Task> act
    ) =>
        new TriggerFlow<T>(origin, act);

    /// <summary>This flow with an action applied to every spawned value.</summary>
    public static IFlow<T> Effect<T>(
        this IFlow<T> origin, Action<T> valueAsAct
    ) =>
        new EffectFlow<T>(origin, valueAsAct);

    /// <summary>This flow with an async function applied to every spawned value.</summary>
    public static IFlow<T> Effect<T>(
        this IFlow<T> origin, Func<T, Task> valueAsAct
    ) =>
        new EffectFlow<T>(origin, valueAsAct);

    /// <summary>This flow with every spawned value crafted by a function.</summary>
    public static IFlow<TSpawned> Craft<T, TSpawned>(
        this IFlow<T> origin, Func<T, TSpawned> valueAsCrafted
    ) =>
        new CraftFlow<T, TSpawned>(origin, valueAsCrafted);

    /// <summary>This flow with every spawned value crafted by an async function.</summary>
    public static IFlow<TSpawned> Craft<T, TSpawned>(
        this IFlow<T> origin, Func<T, Task<TSpawned>> valueAsCrafted
    ) =>
        new CraftFlow<T, TSpawned>(origin, valueAsCrafted);

    /// <summary>This flow with one of two reactions acting on every spawned value, the one the condition picks — it is asked anew for every value.</summary>
    public static IFlow<T> Branch<T>(
        this IFlow<T> origin, Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse
    ) =>
        new BranchFlow<T>(origin, condition, onTrue, onFalse);

    /// <summary>This flow with every spawned value crafted by one of two crafts, the one the condition picks — it is asked anew for every value.</summary>
    public static IFlow<TSpawned> Branch<T, TSpawned>(
        this IFlow<T> origin,
        Func<bool> condition,
        ICraft<T, TSpawned> onTrue,
        ICraft<T, TSpawned> onFalse
    ) =>
        new BranchFlow<T, TSpawned>(origin, condition, onTrue, onFalse);

    /// <summary>This flow with one of two triggers fired after every spawned value, the one the condition picks — it is asked anew for every value.</summary>
    public static IFlow<T> Branch<T>(
        this IFlow<T> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        new BranchFlow<T>(origin, condition, onTrue, onFalse);
}
