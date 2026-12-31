using System.Runtime.CompilerServices;
using Eluvion.Craft;
using Eluvion.Effect;

namespace Eluvion.Trigger;

/// <summary>Extension methods on a trigger: steps written as functions, and a branch.</summary>
public static partial class TriggerSmarts
{
    /// <summary>This trigger, followed by an action.</summary>
    public static ITrigger Trigger(this ITrigger origin, Action act) =>
        origin.Trigger(new AsTrigger(act));

    /// <summary>This trigger, followed by an async action.</summary>
    public static ITrigger Trigger(this ITrigger origin, Func<Task> act) =>
        origin.Trigger(new AsTrigger(act));

    /// <summary>This trigger, followed by a cancellable async action.</summary>
    [OverloadResolutionPriority(1)]
    public static ITrigger Trigger(this ITrigger origin, Func<CancellationToken, Task> act) =>
        origin.Trigger(new AsTrigger(act));

    /// <summary>Effect that fires this trigger before an action takes its input.</summary>
    public static IEffect<TInput> Effect<TInput>(this ITrigger origin, Action<TInput> valueAsAct) =>
        origin.Effect(new AsEffect<TInput>(valueAsAct));

    /// <summary>Effect that fires this trigger before an async function takes its input.</summary>
    public static IEffect<TInput> Effect<TInput>(this ITrigger origin, Func<TInput, Task> valueAsAct) =>
        origin.Effect(new AsEffect<TInput>(valueAsAct));

    /// <summary>Effect that fires this trigger before a cancellable async function takes its input.</summary>
    [OverloadResolutionPriority(1)]
    public static IEffect<TInput> Effect<TInput>(this ITrigger origin, Func<TInput, CancellationToken, Task> valueAsAct) =>
        origin.Effect(new AsEffect<TInput>(valueAsAct));

    /// <summary>Craft that fires this trigger before a function transforms its input.</summary>
    public static ICraft<TInput, TCrafted> Craft<TInput, TCrafted>(
        this ITrigger origin,
        Func<TInput, TCrafted> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<TInput, TCrafted>(valueAsCrafted));

    /// <summary>Craft that fires this trigger before an async function transforms its input.</summary>
    public static ICraft<TInput, TCrafted> Craft<TInput, TCrafted>(
        this ITrigger origin,
        Func<TInput, Task<TCrafted>> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<TInput, TCrafted>(valueAsCrafted));

    /// <summary>Craft that fires this trigger before a cancellable async function transforms its input.</summary>
    [OverloadResolutionPriority(1)]
    public static ICraft<TInput, TCrafted> Craft<TInput, TCrafted>(
        this ITrigger origin,
        Func<TInput, CancellationToken, Task<TCrafted>> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<TInput, TCrafted>(valueAsCrafted));

    /// <summary>Effect that fires this trigger and then runs one of two effects, chosen by the condition at every yield.</summary>
    public static IEffect<TInput> Branch<TInput>(
        this ITrigger origin, Func<bool> condition, IEffect<TInput> onTrue, IEffect<TInput> onFalse
    ) =>
        origin.Effect(new BranchAsEffect<TInput>(condition, onTrue, onFalse));

    /// <summary>Craft that fires this trigger and then transforms its input with one of two crafts, chosen by the condition at every yield.</summary>
    public static ICraft<TInput, TCrafted> Branch<TInput, TCrafted>(
        this ITrigger origin,
        Func<bool> condition,
        ICraft<TInput, TCrafted> onTrue,
        ICraft<TInput, TCrafted> onFalse
    ) =>
        origin.Craft(new BranchAsCraft<TInput, TCrafted>(condition, onTrue, onFalse));

    /// <summary>This trigger, followed by one of two triggers, chosen by the condition each time it fires.</summary>
    public static ITrigger Branch(
        this ITrigger origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        origin.Trigger(new BranchAsTrigger(condition, onTrue, onFalse));
}
