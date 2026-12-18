using Eluvion.Craft;
using Eluvion.Effect;

namespace Eluvion.Trigger;

public static partial class TriggerSmarts
{
    public static ITrigger Trigger(this ITrigger origin, Action trigger) => 
        origin.Trigger(
            new AsTrigger(trigger)
        );
    
    public static ITrigger Trigger(this ITrigger origin, Func<Task> trigger) => 
        origin.Trigger(
            new AsTrigger(trigger)
        );
    
    public static IEffect<TInput> Effect<TInput>(this ITrigger origin, Action<TInput> effect) => 
        origin.Effect(
            new AsEffect<TInput>(effect)
        );

    public static IEffect<TInput> Effect<TInput>(this ITrigger origin, Func<TInput, Task> effect) => 
        origin.Effect(
            new AsEffect<TInput>(effect)
        );
    
    public static ICraft<TInput, TCrafted> Craft<TInput, TCrafted>(
        this ITrigger origin, 
        Func<TInput, TCrafted> craft
    ) =>
        origin.Craft(
            new AsCraft<TInput, TCrafted>(craft)
        );
    
    public static ICraft<TInput, TCrafted> Craft<TInput, TCrafted>(
        this ITrigger origin, 
        Func<TInput, Task<TCrafted>> craft
    ) =>
        origin.Craft(
            new AsCraft<TInput, TCrafted>(craft)
        );

    /// <summary>An effect firing this trigger and then acting through one of two reactions, the one the condition picks at every yield.</summary>
    public static IEffect<TInput> Branch<TInput>(
        this ITrigger origin, Func<bool> condition, IEffect<TInput> onTrue, IEffect<TInput> onFalse
    ) =>
        origin.Effect(
            new EffectBranch<TInput>(condition, onTrue, onFalse)
        );

    /// <summary>A craft firing this trigger and then transforming through one of two crafts, the one the condition picks at every yield.</summary>
    public static ICraft<TInput, TCrafted> Branch<TInput, TCrafted>(
        this ITrigger origin,
        Func<bool> condition,
        ICraft<TInput, TCrafted> onTrue,
        ICraft<TInput, TCrafted> onFalse
    ) =>
        origin.Craft(
            new CraftBranch<TInput, TCrafted>(condition, onTrue, onFalse)
        );

    /// <summary>This trigger with one of two triggers fired after itself, the one the condition picks at every fire.</summary>
    public static ITrigger Branch(
        this ITrigger origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        origin.Trigger(
            new TriggerBranch(condition, onTrue, onFalse)
        );
}
