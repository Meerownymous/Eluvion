namespace Eluvion.Effect;

/// <summary>An effect made of one of two, with a trigger fired ahead of it.</summary>
public sealed class BranchAfterTrigger<T>(
    ITrigger origin,
    Func<bool> condition,
    IEffect<T> onTrue,
    IEffect<T> onFalse
) : EffectEnvelope<T>(
    origin.Effect(
        new EffectBranch<T>(condition, onTrue, onFalse)
    )
);
