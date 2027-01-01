namespace Apia.StandIn.Planting;

/// <summary>One entity and what belongs to it, replacing whatever is stored under their ids.</summary>
public sealed class PlantableEntity<T>(T entity, params IBelonging<T>[] belongings)
    : PlantableEnvelope(async branch =>
    {
        await branch.Save(entity);
        foreach (var belonging in belongings)
            await belonging.Of(entity)
                .Stage(branch);
    });
