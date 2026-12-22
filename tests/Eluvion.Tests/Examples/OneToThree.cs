using Eluvion.Flow;
using Eluvion.Tests.Flow;

namespace Eluvion.Tests.Examples;

/// <summary>A flow of the numbers one to three.</summary>
public sealed class OneToThree() : FlowEnvelope<int>(
    new AsFlow<int>(
        new AsAsync<int>([1, 2, 3])
    )
);
