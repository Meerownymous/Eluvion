using Eluvion.Effect;

namespace Eluvion.Seed;

/// <summary>A branch to open on a seed, acting on its value with one of two effects, the one the condition picks.</summary>
public sealed class EffectBranchOpening<T>(Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse)
    : IOpening<ISeed<T>, ISeed<T>>
{
    public ISeed<T> Opened(ISeed<T> origin, IExtending extending) =>
        origin.Effect(
            new EffectBranch<T>(
                condition,
                extending.Extended(onTrue),
                extending.Extended(onFalse)
            )
        );
}
