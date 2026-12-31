using Eluvion.Craft;

namespace Eluvion.Tests.Examples;

/// <summary>Craft that writes each token it gets into the given list and passes the value on.</summary>
public sealed class NotedToken<T>(IList<CancellationToken> tokens) : CraftEnvelope<T, T>((value, cancel) =>
{
    tokens.Add(cancel);
    return Task.FromResult(value);
})
{ }
