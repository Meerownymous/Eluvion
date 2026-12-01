using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Trigger;
using Tonga;

namespace Eluvion.Flow;

public static partial class FlowSmarts
{
    public static IFlow<T> Trigger<T>(
        this IFlow<T> origin, Action trigger
    ) => origin.Trigger(new AsTrigger(trigger));

    public static IFlow<T> Trigger<T>(
        this IFlow<T> origin, Func<Task> trigger
    ) => origin.Trigger(new AsTrigger(trigger));

    public static IFlow<T> Effect<T>(
        this IFlow<T> origin, Action<T> effect
    ) => origin.Effect(new AsEffect<T>(effect));

    public static IFlow<T> Effect<T>(
        this IFlow<T> origin, Func<T, Task> effect
    ) => origin.Effect(new AsEffect<T>(effect));

    public static IFlow<TSpawned> Craft<T, TSpawned>(
        this IFlow<T> origin, Func<T, TSpawned> craft
    ) => origin.Craft(new AsCraft<T, TSpawned>(craft));

    public static IFlow<TSpawned> Craft<T, TSpawned>(
        this IFlow<T> origin, Func<T, Task<TSpawned>> craft
    ) => origin.Craft(new AsCraft<T, TSpawned>(craft));

    /// <summary>This flow with one of two reactions acting on every spawned value, the one the fact picks.</summary>
    public static IFlow<T> Ternary<T>(
        this IFlow<T> origin, IFact condition, IEffect<T> onTrue, IEffect<T> onFalse
    ) => origin.Effect(new Ternary<T>(condition, onTrue, onFalse));

    /// <summary>This flow with one of two reactions acting on every spawned value, the one the condition picks — it is asked anew for every value.</summary>
    public static IFlow<T> Ternary<T>(
        this IFlow<T> origin, Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse
    ) => origin.Effect(new Ternary<T>(condition, onTrue, onFalse));
}
