using System.Runtime.CompilerServices;
using Eluvion.Effect;
using Eluvion.Trigger;

namespace Eluvion.Craft;

/// <summary>Extension methods on a craft: steps written as functions, and a branch.</summary>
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

    /// <summary>This craft, followed by one of two effects on its output, chosen by the condition at every yield.</summary>
    public static ICraft<TInput, TCrafted> Branch<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin,
        Func<bool> condition,
        IEffect<TCrafted> onTrue,
        IEffect<TCrafted> onFalse
    ) =>
        origin.Effect(new BranchAsEffect<TCrafted>(condition, onTrue, onFalse));

    /// <summary>This craft, followed by one of two triggers, chosen by the condition at every yield.</summary>
    public static ICraft<TInput, TCrafted> Branch<TInput, TCrafted>(
        this ICraft<TInput, TCrafted> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        origin.Trigger(new BranchAsTrigger(condition, onTrue, onFalse));
}
