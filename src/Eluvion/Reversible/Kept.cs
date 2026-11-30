using Eluvion.Effect;

namespace Eluvion.Reversible;

/// <summary>A reversal that leaves what its effect did in place.</summary>
public sealed class Kept<T>() : EffectEnvelope<T>(_ => { })
{ }
