namespace Eluvion.Effect;

/// <summary>Effect that runs one of two effects, chosen by its condition at every yield.</summary>
public sealed class BranchAsEffect<T>(Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse)
    : EffectEnvelope<T>((value, cancel) =>
        (condition() ? onTrue : onFalse).Act(value, cancel)
    )
{ }
