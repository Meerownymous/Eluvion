using Tonga;
using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Trigger;

namespace Eluvion.Seed;

public static partial class SeedSmarts
{
    public static ISeed<TSeed> Trigger<TSeed>(
        this ISeed<TSeed> origin, Action trigger
    ) =>
        origin.Trigger(
            new AsTrigger(trigger)
        );

    public static ISeed<TSeed> Trigger<TSeed>(
        this ISeed<TSeed> origin, Func<Task> trigger
    ) =>
        origin.Trigger(
            new AsTrigger(trigger)
        );

    public static ISeed<TSeed> Effect<TSeed>(
        this ISeed<TSeed> origin, Action<TSeed> effect
    ) =>
        origin.Effect(
            new AsEffect<TSeed>(effect)
        );

    public static ISeed<TSeed> Effect<TSeed>(
        this ISeed<TSeed> origin, Func<TSeed, Task> effect
    ) =>
        origin.Effect(
            new AsEffect<TSeed>(effect)
        );

    public static ISeed<TCrafted> Craft<TSeed, TCrafted>(
        this ISeed<TSeed> origin, Func<TSeed, TCrafted> craft
    ) =>
        origin.Craft(
            new AsCraft<TSeed, TCrafted>(craft)
        );

    public static ISeed<TCrafted> Craft<TSeed, TCrafted>(
        this ISeed<TSeed> origin, Func<TSeed, Task<TCrafted>> craft
    ) =>
        origin.Craft(
            new AsCraft<TSeed, TCrafted>(craft)
        );

    /// <summary>This seed with one of two reactions acting on its value, the one the condition picks at every yield.</summary>
    public static ISeed<TSeed> Branch<TSeed>(
        this ISeed<TSeed> origin, Func<bool> condition, IEffect<TSeed> onTrue, IEffect<TSeed> onFalse
    ) =>
        origin.Effect(
            new EffectBranch<TSeed>(condition, onTrue, onFalse)
        );

    /// <summary>This seed with its value crafted by one of two crafts, the one the condition picks at every yield.</summary>
    public static ISeed<TCrafted> Branch<TSeed, TCrafted>(
        this ISeed<TSeed> origin,
        Func<bool> condition,
        ICraft<TSeed, TCrafted> onTrue,
        ICraft<TSeed, TCrafted> onFalse
    ) =>
        origin.Craft(
            new CraftBranch<TSeed, TCrafted>(condition, onTrue, onFalse)
        );

    /// <summary>This seed with one of two triggers fired after yielding, the one the condition picks at every yield.</summary>
    public static ISeed<TSeed> Branch<TSeed>(
        this ISeed<TSeed> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        origin.Trigger(
            new TriggerBranch(condition, onTrue, onFalse)
        );

    /// <summary>This seed with one of two reactions acting on its values — the met one where the values
    /// are at least as many as the bound, the short one where they are fewer. The values are counted at
    /// every yield, and they travel on unchanged whichever reaction ran.</summary>
    public static ISeed<IEnumerable<T>> AtLeast<T>(
        this ISeed<IEnumerable<T>> origin,
        int bound,
        IEffect<IEnumerable<T>> onMet,
        IEffect<IEnumerable<T>> onShort
    ) =>
        origin.Effect(
            new AtLeast<T>(bound, onMet, onShort)
        );

    /// <summary>
    /// This seed with its value crafted through the first of the cases that answers for it, and through
    /// the given craft where none does. The cases are asked at every yield.
    /// </summary>
    public static ISeed<TCrafted> Switch<TSeed, TCrafted>(
        this ISeed<TSeed> origin,
        IEnumerable<ICraft<TSeed, IOptional<TCrafted>>> cases,
        ICraft<TSeed, TCrafted> otherwise
    ) =>
        origin.Craft(
            new CraftSwitch<TSeed, TCrafted>(cases, otherwise)
        );
}
