using Eluvion.Effect;

namespace Eluvion.Tests.Examples;

/// <summary>
/// An effect that writes a note into the given list, so that a test can read back what ran
/// and in which order.
/// </summary>
public sealed class InOrder<T>(IList<string> order, Func<T, string> note)
    : EffectEnvelope<T>(ipt =>
        order.Add(
            note(ipt)
        )
    )
{
    /// <summary>An effect that writes the same note whatever its input.</summary>
    public InOrder(IList<string> order, string note) : this(order, _ => note)
    { }
}
