using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Trigger;

namespace Eluvion.Seed;

public static partial class SeedSmarts
{
    public static ISeed<TSeed> Trigger<TSeed>(
        this ISeed<TSeed> origin, Action trigger
    ) => origin.Trigger(new AsTrigger(trigger));

    public static ISeed<TSeed> Trigger<TSeed>(
        this ISeed<TSeed> origin, Func<Task> trigger
    ) => origin.Trigger(new AsTrigger(trigger));

    public static ISeed<TSeed> Effect<TSeed>(
        this ISeed<TSeed> origin, Action<TSeed> effect
    ) => origin.Effect(new AsEffect<TSeed>(effect));

    public static ISeed<TSeed> Effect<TSeed>(
        this ISeed<TSeed> origin, Func<TSeed, Task> effect
    ) => origin.Effect(new AsEffect<TSeed>(effect));

    public static ISeed<TCrafted> Craft<TSeed, TCrafted>(
        this ISeed<TSeed> origin, Func<TSeed, TCrafted> craft
    ) => origin.Craft(new AsCraft<TSeed, TCrafted>(craft));

    public static ISeed<TCrafted> Craft<TSeed, TCrafted>(
        this ISeed<TSeed> origin, Func<TSeed, Task<TCrafted>> craft
    ) => origin.Craft(new AsCraft<TSeed, TCrafted>(craft));

    /// <summary>This seed with one of two reactions acting on its value, the one the condition picks at every yield.</summary>
    public static ISeed<TSeed> Branch<TSeed>(
        this ISeed<TSeed> origin, Func<bool> condition, IEffect<TSeed> onTrue, IEffect<TSeed> onFalse
    ) => origin.Effect(new EffectBranch<TSeed>(condition, onTrue, onFalse));

    /// <summary>This seed with its value crafted by one of two crafts, the one the condition picks at every yield.</summary>
    public static ISeed<TCrafted> Branch<TSeed, TCrafted>(
        this ISeed<TSeed> origin,
        Func<bool> condition,
        ICraft<TSeed, TCrafted> onTrue,
        ICraft<TSeed, TCrafted> onFalse
    ) => origin.Craft(new CraftBranch<TSeed, TCrafted>(condition, onTrue, onFalse));

    /// <summary>This seed with one of two triggers fired after yielding, the one the condition picks at every yield.</summary>
    public static ISeed<TSeed> Branch<TSeed>(
        this ISeed<TSeed> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) => origin.Trigger(new TriggerBranch(condition, onTrue, onFalse));
}
