using Eluvion.Effect;

namespace Eluvion.Tests.Examples;

/// <summary>Effect that always throws the given exception.</summary>
public sealed class Broken<T>(Exception cause) : EffectEnvelope<T>(new Action<T>(_ => throw cause))
{ }
