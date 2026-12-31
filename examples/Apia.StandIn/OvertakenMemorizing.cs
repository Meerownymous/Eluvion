using Apia.Memory;
using Apia.Memory.Branch;

namespace Apia.StandIn;

/// <summary>Memorizing whose first branch answers its commit with Stale, and whose later branches commit.</summary>
public sealed class OvertakenMemorizing(IMemorizing inner) : IMemorizing
{
    private readonly Queue<IMemorizing> overtaken = new([new StaleAnsweringMemorizing(inner)]);

    public IBranch NewBranch() =>
        overtaken
            .TryDequeue(out var stale)
                ? stale.NewBranch()
                : inner.NewBranch();
}
