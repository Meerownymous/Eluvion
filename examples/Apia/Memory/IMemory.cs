using Apia.Memory.Scope;
using Apia.Memory.Branch;

namespace Apia.Memory;

/// <summary>Stored entities, read through a recall and changed through branches.</summary>
public interface IMemory
{
    /// <summary>Content of this memory.</summary>
    IRecall Recall();

    /// <summary>Side that changes the content of this memory.</summary>
    IMemorizing Memorizing();

    /// <summary>This memory limited to the given scopes, which also apply to its warps.</summary>
    IMemory Scoped(IScopes scopes);
}
