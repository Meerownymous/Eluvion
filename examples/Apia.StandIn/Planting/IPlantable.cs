using Apia.Memory;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using OneOf;

namespace Apia.StandIn.Planting;

/// <summary>Entities that can be planted into a memory, on their own or as part of a larger whole.</summary>
public interface IPlantable
{
    /// <summary>Stages the entities in the branch without committing them.</summary>
    Task Stage(IBranch branch);

    /// <summary>
    /// Outcome of saving the entities in one commit: <see cref="Committed"/>, or <see cref="Stale"/> if nothing was written.
    /// </summary>
    Task<OneOf<Committed, Stale>> Plant(IMemory memory);
}
