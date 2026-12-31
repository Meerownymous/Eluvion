namespace Apia.StandIn.Planting;

/// <summary>Several plantables as one, where the later of two entities with the same id is saved.</summary>
public sealed class Scenario(params IPlantable[] parts)
    : PlantableEnvelope(async branch =>
    {
        foreach (var part in parts)
            await part.Stage(branch);
    });
