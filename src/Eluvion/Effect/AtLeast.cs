namespace Eluvion.Effect;

/// <summary>
/// An effect that acts through one reaction where there are at least as many values as the bound, and through another
/// where there are fewer.
/// </summary>
public sealed class AtLeast<T>(int bound, IEffect<IEnumerable<T>> onMet, IEffect<IEnumerable<T>> onShort)
    : EffectEnvelope<IEnumerable<T>>(async ipt =>
    {
        var counted = ipt.ToList();
        await (counted.Count >= bound ? onMet : onShort).Act(counted);
    })
{ }
