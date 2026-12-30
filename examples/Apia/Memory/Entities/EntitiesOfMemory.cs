namespace Apia.Memory.Entities;

/// <summary>Entities in the memory.</summary>
public sealed class EntitiesOfMemory<T>(IMemory memory)
    : EntitiesEnvelope<T>(
        id =>
            memory.Recall()
                .Entities<T>()
                .Entity(id),
        () =>
            memory.Recall()
                .Entities<T>()
                .All(),
        conditions =>
            memory.Recall()
                .Entities<T>()
                .Matching(conditions)
    );
