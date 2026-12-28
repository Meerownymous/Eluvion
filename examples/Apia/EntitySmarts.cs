using Apia.Memory;
using Apia.Memory.Branch;
using Apia.Memory.Entities;

namespace Apia;

/// <summary>Fluent access to the entities of a branch or a memory: <c>branch.Entities&lt;Post&gt;()</c>.</summary>
public static class EntitySmarts
{
    /// <summary>The entities that this branch reads.</summary>
    public static IEntities<T> Entities<T>(this IBranch branch) => new EntitiesOfBranch<T>(branch);

    /// <summary>The entities that this memory reads.</summary>
    public static IEntities<T> Entities<T>(this IMemory memory) => new EntitiesOfMemory<T>(memory);

    /// <summary>The entity with the given id; an id that holds nothing throws <see cref="KeyNotFoundException"/>.</summary>
    // It answers a Task, which no class of ours is.
#pragma warning disable SNIP1025_InstantiatingSmart
    public static Task<T> EntityOrThrow<T>(this IEntities<T> entities, Guid id) =>
        entities.Entity(id)
            .Match(entity => entity, missing => throw new KeyNotFoundException($"There is no {typeof(T).Name} with the id {missing.Id}."));
#pragma warning restore SNIP1025_InstantiatingSmart
}
