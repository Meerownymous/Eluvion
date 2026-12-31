using System.Runtime.CompilerServices;
using Tonga;
using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Trigger;

namespace Eluvion.Seed;

/// <summary>
/// Extension methods on a seed: steps written as functions, a branch, a switch, a section and the answers to an outcome.
/// </summary>
public static partial class SeedSmarts
{
    /// <summary>This seed, followed by an action.</summary>
    public static ISeed<TSeed> Trigger<TSeed>(
        this ISeed<TSeed> origin, Action act
    ) =>
        origin.Trigger(new AsTrigger(act));

    /// <summary>This seed, followed by an async action.</summary>
    public static ISeed<TSeed> Trigger<TSeed>(
        this ISeed<TSeed> origin, Func<Task> act
    ) =>
        origin.Trigger(new AsTrigger(act));

    /// <summary>This seed, followed by a cancellable async action.</summary>
    [OverloadResolutionPriority(1)]
    public static ISeed<TSeed> Trigger<TSeed>(
        this ISeed<TSeed> origin, Func<CancellationToken, Task> act
    ) =>
        origin.Trigger(new AsTrigger(act));

    /// <summary>This seed, followed by an action on its value.</summary>
    public static ISeed<TSeed> Effect<TSeed>(
        this ISeed<TSeed> origin, Action<TSeed> valueAsAct
    ) =>
        origin.Effect(new AsEffect<TSeed>(valueAsAct));

    /// <summary>This seed, followed by an async function on its value.</summary>
    public static ISeed<TSeed> Effect<TSeed>(
        this ISeed<TSeed> origin, Func<TSeed, Task> valueAsAct
    ) =>
        origin.Effect(new AsEffect<TSeed>(valueAsAct));

    /// <summary>This seed, followed by a cancellable async function on its value.</summary>
    [OverloadResolutionPriority(1)]
    public static ISeed<TSeed> Effect<TSeed>(
        this ISeed<TSeed> origin, Func<TSeed, CancellationToken, Task> valueAsAct
    ) =>
        origin.Effect(new AsEffect<TSeed>(valueAsAct));

    /// <summary>This seed, with its value transformed by a function.</summary>
    public static ISeed<TCrafted> Craft<TSeed, TCrafted>(
        this ISeed<TSeed> origin, Func<TSeed, TCrafted> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<TSeed, TCrafted>(valueAsCrafted));

    /// <summary>This seed, with its value transformed by an async function.</summary>
    public static ISeed<TCrafted> Craft<TSeed, TCrafted>(
        this ISeed<TSeed> origin, Func<TSeed, Task<TCrafted>> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<TSeed, TCrafted>(valueAsCrafted));

    /// <summary>This seed, with its value transformed by a cancellable async function.</summary>
    [OverloadResolutionPriority(1)]
    public static ISeed<TCrafted> Craft<TSeed, TCrafted>(
        this ISeed<TSeed> origin, Func<TSeed, CancellationToken, Task<TCrafted>> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<TSeed, TCrafted>(valueAsCrafted));

    /// <summary>This seed, followed by one of two effects on its value, chosen by the condition at every yield.</summary>
    public static ISeed<TSeed> Branch<TSeed>(
        this ISeed<TSeed> origin, Func<bool> condition, IEffect<TSeed> onTrue, IEffect<TSeed> onFalse
    ) =>
        origin.Opened(new BranchAsEffectOpening<TSeed>(condition, onTrue, onFalse));

    /// <summary>This seed, with its value transformed by one of two crafts, chosen by the condition at every yield.</summary>
    public static ISeed<TCrafted> Branch<TSeed, TCrafted>(
        this ISeed<TSeed> origin,
        Func<bool> condition,
        ICraft<TSeed, TCrafted> onTrue,
        ICraft<TSeed, TCrafted> onFalse
    ) =>
        origin.Opened(new BranchAsCraftOpening<TSeed, TCrafted>(condition, onTrue, onFalse));

    /// <summary>This seed, followed by one of two triggers, chosen by the condition at every yield.</summary>
    public static ISeed<TSeed> Branch<TSeed>(
        this ISeed<TSeed> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        origin.Opened(new BranchAsTriggerOpening<TSeed>(condition, onTrue, onFalse));

    /// <summary>
    /// This seed, followed by one effect if it has at least as many values as the bound, and another if it has fewer.
    /// </summary>
    public static ISeed<IEnumerable<T>> AtLeast<T>(
        this ISeed<IEnumerable<T>> origin,
        int bound,
        IEffect<IEnumerable<T>> onMet,
        IEffect<IEnumerable<T>> onShort
    ) =>
        origin.Opened(new AtLeastOpening<T>(bound, onMet, onShort));

    /// <summary>
    /// This seed, with its value transformed by the first case that has an answer for it, or by another craft if none does.
    /// </summary>
    public static ISeed<TCrafted> Switch<TSeed, TCrafted>(
        this ISeed<TSeed> origin,
        IEnumerable<ICraft<TSeed, IOptional<TCrafted>>> cases,
        ICraft<TSeed, TCrafted> otherwise
    ) =>
        origin.Opened(new SwitchOpening<TSeed, TCrafted>(cases, otherwise));
}
