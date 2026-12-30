namespace Eluvion.Effect;

/// <summary>Effect that behaves like the given one and can be created by implicit conversion.</summary>
public sealed class EffectMorph<TInput>(IEffect<TInput> effect) : EffectEnvelope<TInput>(effect)
{
    public static implicit operator EffectMorph<TInput>(Func<TInput> act) => 
        new(new AsEffect<TInput>(act));
}