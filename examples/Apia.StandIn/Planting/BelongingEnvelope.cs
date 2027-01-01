namespace Apia.StandIn.Planting;

/// <summary>Belonging that a function makes for its owner.</summary>
public abstract class BelongingEnvelope<T>(Func<T, IPlantable> ownerAsBelonging) : IBelonging<T>
{
    /// <summary>Belonging that behaves like the given one.</summary>
    public BelongingEnvelope(IBelonging<T> inner) : this(inner.Of) { }

    public IPlantable Of(T owner) => ownerAsBelonging(owner);
}
