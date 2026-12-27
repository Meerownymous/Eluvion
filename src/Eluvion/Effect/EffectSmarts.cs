using Eluvion.Craft;

namespace Eluvion.Effect;

/// <summary>Extension methods on an effect: steps written as functions, and a branch.</summary>
public static partial class EffectSmarts
{
    /// <summary>This effect with an action fired after acting.</summary>
    public static IEffect<TInput> Trigger<TInput>(
        this IEffect<TInput> origin,
        Action act
    ) =>
        new TriggerEffect<TInput>(origin, act);

    /// <summary>This effect with an async action fired after acting.</summary>
    public static IEffect<TInput> Trigger<TInput>(
        this IEffect<TInput> origin,
        Func<Task> act
    ) =>
        new TriggerEffect<TInput>(origin, act);

    /// <summary>This effect with an action applied to the same input after it.</summary>
    public static IEffect<TInput> Effect<TInput>(
        this IEffect<TInput> origin,
        Action<TInput> valueAsAct
    ) =>
        new EffectLink<TInput>(
            origin,
            new AsEffect<TInput>(valueAsAct)
        );

    /// <summary>This effect with an async function applied to the same input after it.</summary>
    public static IEffect<TInput> Effect<TInput>(
        this IEffect<TInput> origin,
        Func<TInput, Task> valueAsAct
    ) =>
        new EffectLink<TInput>(
            origin,
            new AsEffect<TInput>(valueAsAct)
        );

    /// <summary>A craft that applies this effect to its input before a function crafts it.</summary>
    public static ICraft<TInput, TCrafted> Craft<TInput, TCrafted>(
        this IEffect<TInput> origin,
        Func<TInput, TCrafted> valueAsCrafted
    ) =>
        new CraftLink<TInput, TInput, TCrafted>(
            new Unchanged<TInput>(origin),
            new AsCraft<TInput, TCrafted>(valueAsCrafted)
        );

    /// <summary>A craft that applies this effect to its input before an async function crafts it.</summary>
    public static ICraft<TInput, TCrafted> Craft<TInput, TCrafted>(
        this IEffect<TInput> origin,
        Func<TInput, Task<TCrafted>> valueAsCrafted
    ) =>
        new CraftLink<TInput, TInput, TCrafted>(
            new Unchanged<TInput>(origin),
            new AsCraft<TInput, TCrafted>(valueAsCrafted)
        );

    /// <summary>This effect with one of two reactions acting on the same input after it, the one the condition picks at every yield.</summary>
    public static IEffect<TInput> Branch<TInput>(
        this IEffect<TInput> origin, Func<bool> condition, IEffect<TInput> onTrue, IEffect<TInput> onFalse
    ) =>
        new BranchEffect<TInput>(origin, condition, onTrue, onFalse);

    /// <summary>This effect with its input crafted by one of two crafts after acting, the one the condition picks at every yield.</summary>
    public static ICraft<TInput, TCrafted> Branch<TInput, TCrafted>(
        this IEffect<TInput> origin,
        Func<bool> condition,
        ICraft<TInput, TCrafted> onTrue,
        ICraft<TInput, TCrafted> onFalse
    ) =>
        new BranchCraft<TInput, TCrafted>(origin, condition, onTrue, onFalse);

    /// <summary>This effect with one of two triggers fired after acting, the one the condition picks at every yield.</summary>
    public static IEffect<TInput> Branch<TInput>(
        this IEffect<TInput> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse
    ) =>
        new BranchEffect<TInput>(origin, condition, onTrue, onFalse);
}
