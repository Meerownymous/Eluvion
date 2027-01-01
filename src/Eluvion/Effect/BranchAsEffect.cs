namespace Eluvion.Effect;

/// <summary>Effect that runs one of two effects, chosen by its condition at every yield.</summary>
public sealed class BranchAsEffect<T>(Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse)
    : EffectEnvelope<T>((value, cancel) =>
        (condition() ? onTrue : onFalse).Act(value, cancel)
    )
{ }

public static partial class EffectSmarts
{
    /// <summary>This effect, followed by one of two effects on the same input, chosen by the condition at every yield.</summary>
    public static IEffect<TInput> Branch<TInput>(
        this IEffect<TInput> origin, Func<bool> condition, IEffect<TInput> onTrue, IEffect<TInput> onFalse
    ) =>
        origin.Effect(new BranchAsEffect<TInput>(condition, onTrue, onFalse));
}
