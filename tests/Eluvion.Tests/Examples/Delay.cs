using Eluvion.Effect;

namespace Eluvion.Tests.Examples;

/// <summary>Effect that waits as many milliseconds as its input says.</summary>
public sealed class Delay() : EffectEnvelope<int>(Task.Delay)
{ }
