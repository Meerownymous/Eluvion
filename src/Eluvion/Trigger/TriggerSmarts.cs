using Eluvion.Craft;
using Eluvion.Effect;

namespace Eluvion.Trigger;

/// <summary>Extension methods on a trigger: steps written as functions, and a branch.</summary>
public static partial class TriggerSmarts
{
    /// <summary>This trigger with an action fired after itself.</summary>
    public static ITrigger Trigger(this ITrigger origin, Action deed) =>
        origin.Trigger(
            new AsTrigger(deed)
        );

    /// <summary>This trigger with an async action fired after itself.</summary>
    public static ITrigger Trigger(this ITrigger origin, Func<Task> deed) =>
        origin.Trigger(
            new AsTrigger(deed)
        );

    /// <summary>An effect that fires this trigger before an action takes its input.</summary>
    public static IEffect<TInput> Effect<TInput>(this ITrigger origin, Action<TInput> valueAsDeed) =>
        origin.Effect(
            new AsEffect<TInput>(valueAsDeed)
        );

    /// <summary>An effect that fires this trigger before an async function takes its input.</summary>
    public static IEffect<TInput> Effect<TInput>(this ITrigger origin, Func<TInput, Task> valueAsDeed) =>
        origin.Effect(
            new AsEffect<TInput>(valueAsDeed)
        );

    /// <summary>A craft that fires this trigger before a function crafts its input.</summary>
    public static ICraft<TInput, TCrafted> Craft<TInput, TCrafted>(
        this ITrigger origin,
        Func<TInput, TCrafted> valueAsCrafted
    ) =>
        origin.Craft(
            new AsCraft<TInput, TCrafted>(valueAsCrafted)
        );

    /// <summary>A craft that fires this trigger before an async function crafts its input.</summary>
    public static ICraft<TInput, TCrafted> Craft<TInput, TCrafted>(
        this ITrigger origin,
        Func<TInput, Task<TCrafted>> valueAsCrafted
    ) =>
        origin.Craft(
            new AsCraft<TInput, TCrafted>(valueAsCrafted)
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
