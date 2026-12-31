namespace Apia.StandIn.Planting;

/// <summary>Entities that belong to another entity.</summary>
public interface IBelonging<T>
{
    /// <summary>Entities that belong to this owner.</summary>
    IPlantable Of(T owner);
}
