using Eluvion.Craft;
using Eluvion.Effect;

namespace Eluvion.Trigger;

/// <summary>Extension methods on a trigger: steps written as functions, and a branch.</summary>
public static partial class TriggerSmarts
{
    /// <summary>This trigger with an action fired after itself.</summary>
    public static ITrigger Trigger(this ITrigger origin, Action act) =>
        new TriggerLink(
            origin,
            new AsTrigger(act)
        );

    /// <summary>This trigger with an async action fired after itself.</summary>
    public static ITrigger Trigger(this ITrigger origin, Func<Task> act) =>
        new TriggerLink(
            origin,
            new AsTrigger(act)
        );

    /// <summary>An effect that fires this trigger before an action takes its input.</summary>
    public static IEffect<TInput> Effect<TInput>(this ITrigger origin, Action<TInput> valueAsAct) =>
        new EffectLink<TInput>(
            new AsEffect<TInput>(origin),
            new AsEffect<TInput>(valueAsAct)
        );

    /// <summary>An effect that fires this trigger before an async function takes its input.</summary>
    public static IEffect<TInput> Effect<TInput>(this ITrigger origin, Func<TInput, Task> valueAsAct) =>
        new EffectLink<TInput>(
            new AsEffect<TInput>(origin),
            new AsEffect<TInput>(valueAsAct)
        );

    /// <summary>A craft that fires this trigger before a function crafts its input.</summary>
    public static ICraft<TInput, TCrafted> Craft<TInput, TCrafted>(
        this ITrigger origin,
        Func<TInput, TCrafted> valueAsCrafted
    ) =>
        new CraftLink<TInput, TInput, TCrafted>(
            new Unchanged<TInput>(origin),
            new AsCraft<TInput, TCrafted>(valueAsCrafted)
        );

    /// <summary>A craft that fires this trigger before an async function crafts its input.</summary>
    public static ICraft<TInput, TCrafted> Craft<TInput, TCrafted>(
        this ITrigger origin,
        Func<TInput, Task<TCrafted>> valueAsCrafted
    ) =>
        new CraftLink<TInput, TInput, TCrafted>(
            new Unchanged<TInput>(origin),
            new AsCraft<TInput, TCrafted>(valueAsCrafted)
        );

    /// <summary>An effect firing this trigger and then acting through one of two reactions, the one the condition picks at every yield.</summary>
    public static IEffect<TInput> Branch<TInput>(
        this ITrigger origin, Func<bool> condition, IEffect<TInput> onTrue, IEffect<TInput> onFalse
    ) =>
        new BranchEffect<TInput>(origin, condition, onTrue, onFalse);

    /// <summary>A craft firing this trigger and then transforming through one of two crafts, the one the condition picks at every yield.</summary>
    public static ICraft<TInput, TCrafted> Branch<TInput, TCrafted>(
        this ITrigger origin,
        Func<bool> condition,
        ICraft<TInput, TCrafted> onTrue,
        ICraft<TInput, TCrafted> onFalse
    ) =>
        new BranchCraft<TInput, TCrafted>(origin, condition, onTrue, onFalse);

    /// <summary>This trigger with one of two triggers fired after itself, the one the condition picks at every fire.</summary>
    public static ITrigger Branch(
        this ITrigger origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        new BranchTrigger(origin, condition, onTrue, onFalse);
}
