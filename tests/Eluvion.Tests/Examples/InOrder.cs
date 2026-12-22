using Eluvion.Effect;

namespace Eluvion.Tests.Examples;

/// <summary>An effect that writes a note on each value into the given list.</summary>
public sealed class InOrder<T>(IList<string> order, Func<T, string> valueAsNote)
    : EffectEnvelope<T>(value =>
        order.Add(
            valueAsNote(value)
        )
    )
{
    /// <summary>An effect that writes the same note whatever its input.</summary>
    public InOrder(IList<string> order, string note) : this(order, _ => note)
    { }
}
