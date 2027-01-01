using Apia.Memory;
using Apia.Memory.Branch;
using Apia.Memory.Entities;

namespace Apia;

/// <summary>Fluent access to the entities of a branch or a memory: <c>branch.Entities&lt;Post&gt;()</c>.</summary>
public static class EntitySmarts
{
    /// <summary>Entities as this branch sees them.</summary>
    public static IEntities<T> Entities<T>(this IBranch branch) => new EntitiesOfBranch<T>(branch);

    /// <summary>Entities in this memory.</summary>
    public static IEntities<T> Entities<T>(this IMemory memory) => new EntitiesOfMemory<T>(memory);
}
