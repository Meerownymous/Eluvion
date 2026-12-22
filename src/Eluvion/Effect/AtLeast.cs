namespace Eluvion.Effect;

/// <summary>
/// An effect that acts through one of two reactions: the first where the values reach the bound, the second where they
/// fall short.
/// </summary>
public sealed class AtLeast<T>(int bound, IEffect<IEnumerable<T>> onMet, IEffect<IEnumerable<T>> onShort)
    : EffectEnvelope<IEnumerable<T>>(async value =>
    {
        var counted = value.ToList();
        await (counted.Count >= bound ? onMet : onShort).Act(counted);
    })
{ }
