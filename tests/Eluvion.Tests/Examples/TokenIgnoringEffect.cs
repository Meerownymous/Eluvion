using Eluvion.Effect;

namespace Eluvion.Tests.Examples;

/// <summary>Effect that runs even if the token is cancelled, and notes each value in the given list.</summary>
public sealed class TokenIgnoringEffect<T>(IList<T> values) : EffectEnvelope<T>(_ => { }), IEffect<T>
{
    Task IEffect<T>.Act(T value, CancellationToken cancel)
    {
        values.Add(value);
        return Task.CompletedTask;
    }
}
