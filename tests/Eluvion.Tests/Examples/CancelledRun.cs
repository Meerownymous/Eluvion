using Eluvion.Effect;

namespace Eluvion.Tests.Examples;

/// <summary>Effect that cancels the token of the given source.</summary>
public sealed class CancelledRun<T>(CancellationTokenSource source) : EffectEnvelope<T>(_ => source.Cancel())
{ }
