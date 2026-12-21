using Apia.Memory.Branch;
using Apia.Memory.Scope;

namespace Apia.Memory;

/// <summary>Entities kept, read through a recall and changed through branches.</summary>
public interface IMemory
{
    /// <summary>What this memory holds.</summary>
    IRecall Recall();

    /// <summary>The side that changes what this memory holds.</summary>
    IMemorizing Memorizing();

    /// <summary>This memory within the given scopes.</summary>
    IMemory Scoped(IScopes scopes);
}
