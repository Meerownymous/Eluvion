using Eluvion.Craft;

namespace Eluvion.Reversible;

/// <summary>A finished section, as a craft from the value the section is entered with.</summary>
public sealed class Settled<TOrigin, T>(Func<TOrigin, Task<Noted<T>>> forward)
    : CraftEnvelope<TOrigin, T>(async origin => (await forward(origin)).Value)
{ }
