using Eluvion.Trigger;

namespace Eluvion.Reversible;

/// <summary>Reversal of a section without any steps yet, which takes nothing back.</summary>
public sealed class NothingTaken() : TriggerEnvelope(() => { })
{ }
