using Eluvion.Trigger;

namespace Eluvion.Reversible;

/// <summary>The reversal of a section that has taken no step yet, which takes nothing back.</summary>
public sealed class NothingTaken() : TriggerEnvelope(() => { })
{ }
