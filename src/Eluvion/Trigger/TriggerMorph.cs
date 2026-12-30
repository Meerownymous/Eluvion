namespace Eluvion.Trigger;

/// <summary>Trigger that behaves like the given one and can be created by implicit conversion from an Action.</summary>
public sealed class TriggerMorph(ITrigger trigger) : TriggerEnvelope(trigger)
{
    public static implicit operator TriggerMorph(Action act) => 
        new(new AsTrigger(act));
}