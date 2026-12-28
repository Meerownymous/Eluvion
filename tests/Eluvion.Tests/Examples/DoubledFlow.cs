using Eluvion.Flow;

namespace Eluvion.Tests.Examples;

/// <summary>A flow of numbers, each doubled.</summary>
public sealed class DoubledFlow(IFlow<int> numbers) : FlowEnvelope<int>(
    numbers.Craft(new Doubled())
);
