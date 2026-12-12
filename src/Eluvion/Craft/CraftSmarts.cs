using Eluvion.Effect;
using Eluvion.Trigger;

namespace Eluvion.Craft;

public static partial class CraftSmarts
{
    public static ICraft<TInput, TCrafted> Trigger<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Action trigger
    ) =>
        origin.Trigger(
            new AsTrigger(trigger)
        );
    
    public static ICraft<TInput, TCrafted> Trigger<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Func<Task> trigger
    ) =>
        origin.Trigger(
            new AsTrigger(trigger)
        );
    
    public static ICraft<TInput, TCrafted> Effect<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Action<TCrafted> effect
    ) =>
        origin.Effect(
            new AsEffect<TCrafted>(effect)
        );
    
    public static ICraft<TInput, TCrafted> Effect<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Func<TCrafted, Task> effect
    ) =>
        origin.Effect(
            new AsEffect<TCrafted>(effect)
        );
    
    public static ICraft<TInput, TCraftedFurther> Craft<TInput, TCrafted, TCraftedFurther>(
        this ICraft<TInput, TCrafted> origin, Func<TCrafted, TCraftedFurther> craft
    ) =>
        origin.Craft(
            new AsCraft<TCrafted, TCraftedFurther>(craft)
        );
    
    public static ICraft<TInput, TCraftedFurther> Craft<TInput, TCrafted, TCraftedFurther>(
        this ICraft<TInput, TCrafted> origin, Func<TCrafted, Task<TCraftedFurther>> craft
    ) =>
        origin.Craft(
            new AsCraft<TCrafted, TCraftedFurther>(craft)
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
