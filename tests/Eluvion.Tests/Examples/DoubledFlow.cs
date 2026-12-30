using Eluvion.Flow;

namespace Eluvion.Tests.Examples;

/// <summary>Flow of numbers, each doubled.</summary>
public sealed class DoubledFlow(IFlow<int> numbers) : FlowEnvelope<int>(
    numbers.Craft(new Doubled())
);
