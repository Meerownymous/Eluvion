using Eluvion.Effect;

namespace Eluvion.Tests.Examples;

/// <summary>Effect that writes a note about each value into the given list.</summary>
public sealed class InOrder<T>(IList<string> order, Func<T, string> valueAsNote)
    : EffectEnvelope<T>(value =>
        order.Add(
            valueAsNote(value)
        )
    )
{
    /// <summary>Effect that writes the same note for every input.</summary>
    public InOrder(IList<string> order, string note) : this(order, _ => note)
    { }
}
