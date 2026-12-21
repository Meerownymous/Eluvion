using Eluvion.Effect;
using Eluvion.Watch;

namespace Eluvion.Seed;

/// <summary>A branch to open on a seed, acting on its value with one of two effects, the one the condition picks.</summary>
public sealed class EffectBranchOpening<T>(Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse)
    : IOpening<ISeed<T>, ISeed<T>>
{
    public ISeed<T> Plain(ISeed<T> origin) =>
        origin.Effect(
            new EffectBranch<T>(condition, onTrue, onFalse)
        );

    public ISeed<T> Watched(ISeed<T> origin, IRecording recording) =>
        new EffectBranchOpening<T>(
            condition,
            new WatchedEffect<T>(onTrue, recording),
            new WatchedEffect<T>(onFalse, recording)
        ).Plain(
            new WatchedSeed<T>(origin, recording)
        );
}
