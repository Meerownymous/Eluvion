using Eluvion.Effect;

namespace Eluvion.Reversible;

/// <summary>Reversal that leaves what its effect did as it is.</summary>
public sealed class Kept<T>() : EffectEnvelope<T>(_ => { })
{ }
