namespace Eluvion;

/// <summary>A part of a chain opened on a seed, a section or a flow, each of its steps extended as the chain extends them.</summary>
public interface IOpening<in TOrigin, out TOpened>
{
    /// <summary>This part opened on the given origin, each of its steps handed through the extending beside it.</summary>
    TOpened Opened(TOrigin origin, IExtending extending);
}
