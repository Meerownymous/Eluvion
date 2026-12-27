namespace Eluvion.Effect;

/// <summary>An effect that acts through one of two reactions, the one its condition picks at every yield.</summary>
public sealed class BranchAsEffect<T>(Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse)
    : EffectEnvelope<T>(value =>
        (condition() ? onTrue : onFalse).Act(value)
    )
{ }
