using Eluvion.Effect;

namespace Eluvion.Tests.Examples;

/// <summary>Effect that writes each token it gets into the given list.</summary>
public sealed class NotedToken<T>(IList<CancellationToken> tokens) : EffectEnvelope<T>((_, cancel) =>
{
    tokens.Add(cancel);
    return Task.CompletedTask;
})
{ }
