namespace Eluvion.Effect;

/// <summary>
/// An effect that acts through one of two reactions: the first where the values it is given
/// are at least as many as the bound, the second where they are fewer. The values are walked
/// once when the chain yields, and they travel on unchanged whichever reaction ran.
/// </summary>
public sealed class AtLeast<T>(int bound, IEffect<IEnumerable<T>> onMet, IEffect<IEnumerable<T>> onShort)
    : EffectEnvelope<IEnumerable<T>>(async ipt =>
    {
        var counted = ipt.ToList();
        await (counted.Count >= bound ? onMet : onShort).Act(counted);
    })
{ }
