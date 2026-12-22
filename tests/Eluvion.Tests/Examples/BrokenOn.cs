using Eluvion.Effect;

namespace Eluvion.Tests.Examples;

/// <summary>An effect that throws the given failure for one value and lets every other one pass.</summary>
public sealed class BrokenOn<T>(T breaking, Exception cause) : EffectEnvelope<T>(value =>
{
    if (EqualityComparer<T>.Default.Equals(value, breaking)) throw cause;
    return Task.CompletedTask;
})
{ }
