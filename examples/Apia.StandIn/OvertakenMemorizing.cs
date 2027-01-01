using Apia.Memory.Branch;

namespace Apia.StandIn;

/// <summary>Memorizing whose first branches come from the given ones, one from each, and whose later branches come from the inner one.</summary>
public sealed class OvertakenMemorizing(Queue<IMemorizing> overtaken, IMemorizing inner) : MemorizingEnvelope(() =>
    overtaken.TryDequeue(out var stale)
        ? stale.NewBranch()
        : inner.NewBranch()
)
{
    /// <summary>Memorizing whose first branch answers its commit with Stale, and whose later branches commit.</summary>
    public OvertakenMemorizing(IMemorizing inner) : this(
        new([new StaleAnsweringMemorizing(inner)]),
        inner
    )
    { }
}
