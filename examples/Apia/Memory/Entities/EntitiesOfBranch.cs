using Apia.Memory.Branch;

namespace Apia.Memory.Entities;

/// <summary>Entities as the branch sees them.</summary>
public sealed class EntitiesOfBranch<T>(IBranch branch)
    : EntitiesEnvelope<T>(
        id =>
            branch.Recall()
                .Entities<T>()
                .Entity(id),
        () =>
            branch.Recall()
                .Entities<T>()
                .All(),
        conditions =>
            branch.Recall()
                .Entities<T>()
                .Matching(conditions)
    );
