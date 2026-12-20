using Eluvion.Effect;
using Eluvion.Trigger;

namespace Eluvion.Craft;

/// <summary>Extension methods on a craft: steps written as functions, a branch and a switch.</summary>
public static partial class CraftSmarts
{
    /// <summary>This craft with an action fired after crafting.</summary>
    public static ICraft<TInput, TCrafted> Trigger<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Action deed
    ) =>
        origin.Trigger(
            new AsTrigger(deed)
        );

    /// <summary>This craft with an async action fired after crafting.</summary>
    public static ICraft<TInput, TCrafted> Trigger<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Func<Task> deed
    ) =>
        origin.Trigger(
            new AsTrigger(deed)
        );

    /// <summary>This craft with an action applied to its output.</summary>
    public static ICraft<TInput, TCrafted> Effect<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Action<TCrafted> valueAsDeed
    ) =>
        origin.Effect(
            new AsEffect<TCrafted>(valueAsDeed)
        );

    /// <summary>This craft with an async function applied to its output.</summary>
    public static ICraft<TInput, TCrafted> Effect<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Func<TCrafted, Task> valueAsDeed
    ) =>
        origin.Effect(
            new AsEffect<TCrafted>(valueAsDeed)
        );

    /// <summary>This craft with its output crafted further by a function.</summary>
    public static ICraft<TInput, TCraftedFurther> Craft<TInput, TCrafted, TCraftedFurther>(
        this ICraft<TInput, TCrafted> origin, Func<TCrafted, TCraftedFurther> valueAsCrafted
    ) =>
        origin.Craft(
            new AsCraft<TCrafted, TCraftedFurther>(valueAsCrafted)
        );

    /// <summary>This craft with its output crafted further by an async function.</summary>
    public static ICraft<TInput, TCraftedFurther> Craft<TInput, TCrafted, TCraftedFurther>(
        this ICraft<TInput, TCrafted> origin, Func<TCrafted, Task<TCraftedFurther>> valueAsCrafted
    ) =>
        origin.Craft(
            new AsCraft<TCrafted, TCraftedFurther>(valueAsCrafted)
        );

    /// <summary>This craft with one of two reactions acting on its output, the one the condition picks at every yield.</summary>
    public static ICraft<TInput, TCrafted> Branch<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin,
        Func<bool> condition,
        IEffect<TCrafted> onTrue,
        IEffect<TCrafted> onFalse
    ) =>
        origin.Effect(
            new EffectBranch<TCrafted>(condition, onTrue, onFalse)
        );

    /// <summary>This craft with its output crafted further by one of two crafts, the one the condition picks at every yield.</summary>
    public static ICraft<TInput, TCraftedFurther> Branch<TInput, TCrafted, TCraftedFurther>(
        this ICraft<TInput, TCrafted> origin,
        Func<bool> condition,
        ICraft<TCrafted, TCraftedFurther> onTrue,
        ICraft<TCrafted, TCraftedFurther> onFalse
    ) =>
        origin.Craft(
            new CraftBranch<TCrafted, TCraftedFurther>(condition, onTrue, onFalse)
        );

    /// <summary>This craft with one of two triggers fired after transforming, the one the condition picks at every yield.</summary>
    public static ICraft<TInput, TCrafted> Branch<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        origin.Trigger(
            new TriggerBranch(condition, onTrue, onFalse)
        );
}
