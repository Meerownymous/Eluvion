using Eluvion.Craft;
using Eluvion.Trigger;

namespace Eluvion.Effect;

public static partial class EffectSmarts
{
    public static IEffect<TInput> Trigger<TInput>(
        this IEffect<TInput> origin, 
        Action trigger
    ) =>
        origin.Trigger(
            new AsTrigger(trigger)
        );
    
    public static IEffect<TInput> Trigger<TInput>(
        this IEffect<TInput> origin, 
        Func<Task> trigger
    ) =>
        origin.Trigger(
            new AsTrigger(trigger)
        );
    
    public static IEffect<TInput> Effect<TInput>(
        this IEffect<TInput> origin, 
        Action<TInput> effect
    ) =>
        origin.Effect(
            new AsEffect<TInput>(effect)
        );
    
    public static IEffect<TInput> Effect<TInput>(
        this IEffect<TInput> origin, 
        Func<TInput, Task> effect
    ) =>
        origin.Effect(
            new AsEffect<TInput>(effect)
        );
    
    public static ICraft<TInput, TCrafted> Craft<TInput, TCrafted>(
        this IEffect<TInput> origin, 
        Func<TInput, TCrafted> craft
    ) =>
        origin.Craft(
            new AsCraft<TInput, TCrafted>(craft)
        );
    
    public static ICraft<TInput, TCrafted> Craft<TInput, TCrafted>(
        this IEffect<TInput> origin, 
        Func<TInput, Task<TCrafted>> craft
    ) =>
        origin.Craft(
            new AsCraft<TInput, TCrafted>(craft)
        );

    /// <summary>This effect with one of two reactions acting on the same input after it, the one the condition picks at every yield.</summary>
    public static IEffect<TInput> Branch<TInput>(
        this IEffect<TInput> origin, Func<bool> condition, IEffect<TInput> onTrue, IEffect<TInput> onFalse
    ) =>
        origin.Effect(
            new EffectBranch<TInput>(condition, onTrue, onFalse)
        );

    /// <summary>This effect with its input crafted by one of two crafts after acting, the one the condition picks at every yield.</summary>
    public static ICraft<TInput, TCrafted> Branch<TInput, TCrafted>(
        this IEffect<TInput> origin,
        Func<bool> condition,
        ICraft<TInput, TCrafted> onTrue,
        ICraft<TInput, TCrafted> onFalse
    ) =>
        origin.Craft(
            new CraftBranch<TInput, TCrafted>(condition, onTrue, onFalse)
        );

    /// <summary>This effect with one of two triggers fired after acting, the one the condition picks at every yield.</summary>
    public static IEffect<TInput> Branch<TInput>(
        this IEffect<TInput> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        origin.Trigger(
            new TriggerBranch(condition, onTrue, onFalse)
        );
}
