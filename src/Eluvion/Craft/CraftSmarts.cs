using System.Runtime.CompilerServices;
using Eluvion.Effect;
using Eluvion.Trigger;

namespace Eluvion.Craft;

/// <summary>Extension methods on a craft: steps written as functions, a branch and a switch.</summary>
public static partial class CraftSmarts
{
    /// <summary>This craft, followed by an action that runs after crafting.</summary>
    public static ICraft<TInput, TCrafted> Trigger<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Action act
    ) =>
        origin.Trigger(new AsTrigger(act));

    /// <summary>This craft, followed by an async action that runs after crafting.</summary>
    public static ICraft<TInput, TCrafted> Trigger<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Func<Task> act
    ) =>
        origin.Trigger(new AsTrigger(act));

    /// <summary>This craft, followed by a cancellable async action that runs after crafting.</summary>
    [OverloadResolutionPriority(1)]
    public static ICraft<TInput, TCrafted> Trigger<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Func<CancellationToken, Task> act
    ) =>
        origin.Trigger(new AsTrigger(act));

    /// <summary>This craft, followed by an action on its output.</summary>
    public static ICraft<TInput, TCrafted> Effect<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Action<TCrafted> valueAsAct
    ) =>
        origin.Effect(new AsEffect<TCrafted>(valueAsAct));

    /// <summary>This craft, followed by an async function on its output.</summary>
    public static ICraft<TInput, TCrafted> Effect<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Func<TCrafted, Task> valueAsAct
    ) =>
        origin.Effect(new AsEffect<TCrafted>(valueAsAct));

    /// <summary>This craft, followed by a cancellable async function on its output.</summary>
    [OverloadResolutionPriority(1)]
    public static ICraft<TInput, TCrafted> Effect<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Func<TCrafted, CancellationToken, Task> valueAsAct
    ) =>
        origin.Effect(new AsEffect<TCrafted>(valueAsAct));

    /// <summary>This craft, with its output crafted further by a function.</summary>
    public static ICraft<TInput, TCraftedFurther> Craft<TInput, TCrafted, TCraftedFurther>(
        this ICraft<TInput, TCrafted> origin, Func<TCrafted, TCraftedFurther> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<TCrafted, TCraftedFurther>(valueAsCrafted));

    /// <summary>This craft, with its output crafted further by an async function.</summary>
    public static ICraft<TInput, TCraftedFurther> Craft<TInput, TCrafted, TCraftedFurther>(
        this ICraft<TInput, TCrafted> origin, Func<TCrafted, Task<TCraftedFurther>> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<TCrafted, TCraftedFurther>(valueAsCrafted));

    /// <summary>This craft, with its output crafted further by a cancellable async function.</summary>
    [OverloadResolutionPriority(1)]
    public static ICraft<TInput, TCraftedFurther> Craft<TInput, TCrafted, TCraftedFurther>(
        this ICraft<TInput, TCrafted> origin, Func<TCrafted, CancellationToken, Task<TCraftedFurther>> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<TCrafted, TCraftedFurther>(valueAsCrafted));

    /// <summary>This craft, followed by one of two effects on its output, chosen by the condition at every yield.</summary>
    public static ICraft<TInput, TCrafted> Branch<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin,
        Func<bool> condition,
        IEffect<TCrafted> onTrue,
        IEffect<TCrafted> onFalse
    ) =>
        origin.Effect(new BranchAsEffect<TCrafted>(condition, onTrue, onFalse));

    /// <summary>This craft, with its output crafted further by one of two crafts, chosen by the condition at every yield.</summary>
    public static ICraft<TInput, TCraftedFurther> Branch<TInput, TCrafted, TCraftedFurther>(
        this ICraft<TInput, TCrafted> origin,
        Func<bool> condition,
        ICraft<TCrafted, TCraftedFurther> onTrue,
        ICraft<TCrafted, TCraftedFurther> onFalse
    ) =>
        origin.Craft(new BranchAsCraft<TCrafted, TCraftedFurther>(condition, onTrue, onFalse));

    /// <summary>This craft, followed by one of two triggers, chosen by the condition at every yield.</summary>
    public static ICraft<TInput, TCrafted> Branch<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        origin.Trigger(new BranchAsTrigger(condition, onTrue, onFalse));
}
