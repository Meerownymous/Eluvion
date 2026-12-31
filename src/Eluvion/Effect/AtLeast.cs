namespace Eluvion.Effect;

/// <summary>
/// Effect that runs one of two effects, depending on whether there are at least as many values as the bound.
/// </summary>
public sealed class AtLeast<T>(int bound, IEffect<IEnumerable<T>> onMet, IEffect<IEnumerable<T>> onShort)
    : EffectEnvelope<IEnumerable<T>>(async (value, cancel) =>
    {
        var counted = value.ToList();
        await (counted.Count >= bound ? onMet : onShort).Act(counted, cancel);
    })
{ }
