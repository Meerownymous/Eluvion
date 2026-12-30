namespace Eluvion;

/// <summary>Part of a chain that opens on a seed, a section or a flow, with its steps extended the way the chain extends its own.</summary>
public interface IOpening<in TOrigin, out TOpened>
{
    /// <summary>This part, opened on the given origin, with each of its steps passed through the extending.</summary>
    TOpened Opened(TOrigin origin, IExtending extending);
}
