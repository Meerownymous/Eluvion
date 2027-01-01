using System.Runtime.CompilerServices;
using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Trigger;

namespace Eluvion.Seed;

/// <summary>
/// Extension methods on a seed: steps written as functions, a section and the answers to an outcome.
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
}
