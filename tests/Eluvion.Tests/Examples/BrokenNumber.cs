using Eluvion.Effect;

namespace Eluvion.Tests.Examples;

/// <summary>Effect that always throws, with the number it takes in the message.</summary>
public sealed class BrokenNumber() : EffectEnvelope<int>(
    new Action<int>(number =>
        throw new SectionBroke($"{number} is down")
    )
)
{ }
