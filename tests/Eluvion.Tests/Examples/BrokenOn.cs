using Eluvion.Effect;

namespace Eluvion.Tests.Examples;

/// <summary>Effect that throws the given exception for one value and lets all others pass.</summary>
public sealed class BrokenOn<T>(T breaking, Exception cause) : EffectEnvelope<T>(value =>
{
    if (EqualityComparer<T>.Default.Equals(value, breaking)) throw cause;
    return Task.CompletedTask;
})
{ }
