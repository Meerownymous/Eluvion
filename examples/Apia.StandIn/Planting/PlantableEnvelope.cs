using Apia.Memory;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using OneOf;

namespace Apia.StandIn.Planting;

/// <summary>Plantable made of a function that stages its entities, all planted in one commit.</summary>
public abstract class PlantableEnvelope(Func<IBranch, Task> stage) : IPlantable
{
    /// <summary>Plantable that behaves like the given one.</summary>
    public PlantableEnvelope(IPlantable inner) : this(inner.Stage) { }

    /// <summary>Plantable, made by the function on first use.</summary>
    public PlantableEnvelope(Func<IPlantable> inner)
        : this(new Lazy<IPlantable>(inner))
    {
    }

    private PlantableEnvelope(Lazy<IPlantable> inner) : this(branch => inner.Value.Stage(branch)) { }

    public Task Stage(IBranch branch) => stage(branch);

    public async Task<OneOf<Committed, Stale>> Plant(IMemory memory)
    {
        var branch = memory.Memorizing()
            .NewBranch();
        await stage(branch);
        return await branch.Commit();
    }
}
