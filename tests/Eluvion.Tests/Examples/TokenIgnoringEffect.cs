using Eluvion.Effect;

namespace Eluvion.Tests.Examples;

/// <summary>The given effect, which acts even if the token is cancelled.</summary>
public sealed class TokenIgnoringEffect<T>(IEffect<T> effect) : EffectEnvelope<T>(effect), IEffect<T>
{
    Task IEffect<T>.Act(T value, CancellationToken cancel) => Act(value);
}
