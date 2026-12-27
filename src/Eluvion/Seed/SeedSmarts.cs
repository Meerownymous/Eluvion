using Tonga;

namespace Eluvion.Seed;

/// <summary>
/// Extension methods on a seed: steps written as functions, a branch, a switch, a section and the answers to an outcome.
/// </summary>
public static partial class SeedSmarts
{
    /// <summary>This seed with an action fired after yielding.</summary>
    public static ISeed<TSeed> Trigger<TSeed>(
        this ISeed<TSeed> origin, Action act
    ) =>
        new TriggerSeed<TSeed>(origin, act);

    /// <summary>This seed with an async action fired after yielding.</summary>
    public static ISeed<TSeed> Trigger<TSeed>(
        this ISeed<TSeed> origin, Func<Task> act
    ) =>
        new TriggerSeed<TSeed>(origin, act);

    /// <summary>This seed with an action applied to its value.</summary>
    public static ISeed<TSeed> Effect<TSeed>(
        this ISeed<TSeed> origin, Action<TSeed> valueAsAct
    ) =>
        new EffectSeed<TSeed>(origin, valueAsAct);

    /// <summary>This seed with an async function applied to its value.</summary>
    public static ISeed<TSeed> Effect<TSeed>(
        this ISeed<TSeed> origin, Func<TSeed, Task> valueAsAct
    ) =>
        new EffectSeed<TSeed>(origin, valueAsAct);

    /// <summary>This seed with its value crafted by a function.</summary>
    public static ISeed<TCrafted> Craft<TSeed, TCrafted>(
        this ISeed<TSeed> origin, Func<TSeed, TCrafted> valueAsCrafted
    ) =>
        new CraftSeed<TSeed, TCrafted>(origin, valueAsCrafted);

    /// <summary>This seed with its value crafted by an async function.</summary>
    public static ISeed<TCrafted> Craft<TSeed, TCrafted>(
        this ISeed<TSeed> origin, Func<TSeed, Task<TCrafted>> valueAsCrafted
    ) =>
        new CraftSeed<TSeed, TCrafted>(origin, valueAsCrafted);

    /// <summary>This seed with one of two reactions acting on its value, the one the condition picks at every yield.</summary>
    public static ISeed<TSeed> Branch<TSeed>(
        this ISeed<TSeed> origin, Func<bool> condition, IEffect<TSeed> onTrue, IEffect<TSeed> onFalse
    ) =>
        new BranchSeed<TSeed>(origin, condition, onTrue, onFalse);

    /// <summary>This seed with its value crafted by one of two crafts, the one the condition picks at every yield.</summary>
    public static ISeed<TCrafted> Branch<TSeed, TCrafted>(
        this ISeed<TSeed> origin,
        Func<bool> condition,
        ICraft<TSeed, TCrafted> onTrue,
        ICraft<TSeed, TCrafted> onFalse
    ) =>
        new BranchSeed<TSeed, TCrafted>(origin, condition, onTrue, onFalse);

    /// <summary>This seed with one of two triggers fired after yielding, the one the condition picks at every yield.</summary>
    public static ISeed<TSeed> Branch<TSeed>(
        this ISeed<TSeed> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        new BranchSeed<TSeed>(origin, condition, onTrue, onFalse);

    /// <summary>
    /// This seed with the met reaction acting where it holds at least as many values as the bound, and the short one otherwise.
    /// </summary>
    public static ISeed<IEnumerable<T>> AtLeast<T>(
        this ISeed<IEnumerable<T>> origin,
        int bound,
        IEffect<IEnumerable<T>> onMet,
        IEffect<IEnumerable<T>> onShort
    ) =>
        new AtLeastSeed<T>(origin, bound, onMet, onShort);

    /// <summary>
    /// This seed with its value crafted by the first case that answers for it, and by another craft where none does.
    /// </summary>
    public static ISeed<TCrafted> Switch<TSeed, TCrafted>(
        this ISeed<TSeed> origin,
        IEnumerable<ICraft<TSeed, IOptional<TCrafted>>> cases,
        ICraft<TSeed, TCrafted> otherwise
    ) =>
        new SwitchSeed<TSeed, TCrafted>(origin, cases, otherwise);
}
