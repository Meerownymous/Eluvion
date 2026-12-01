using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Trigger;
using Tonga;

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

    /// <summary>This seed with one of two reactions acting on its value, the one the fact picks.</summary>
    public static ISeed<TSeed> Ternary<TSeed>(
        this ISeed<TSeed> origin, IFact condition, IEffect<TSeed> onTrue, IEffect<TSeed> onFalse
    ) => origin.Effect(new Ternary<TSeed>(condition, onTrue, onFalse));

    /// <summary>This seed with one of two reactions acting on its value, the one the condition picks at every yield.</summary>
    public static ISeed<TSeed> Ternary<TSeed>(
        this ISeed<TSeed> origin, Func<bool> condition, IEffect<TSeed> onTrue, IEffect<TSeed> onFalse
    ) => origin.Effect(new Ternary<TSeed>(condition, onTrue, onFalse));
}
