using Eluvion.Effect;

namespace Eluvion.Tests.Examples;

/// <summary>Effect that lets the given one act and then throws.</summary>
public sealed class BrokenAfter<T>(IEffect<T> effect) : EffectEnvelope<T>(async (value, cancel) =>
{
    await effect.Act(value, cancel);
    throw new SectionBroke("down");
})
{ }
