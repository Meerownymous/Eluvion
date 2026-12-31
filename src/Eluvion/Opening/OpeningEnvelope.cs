namespace Eluvion.Opening;

/// <summary>Part of a chain that opens the way a function says.</summary>
public abstract class OpeningEnvelope<TOrigin, TOpened>(Func<TOrigin, IExtending, TOpened> originAsOpened)
    : IOpening<TOrigin, TOpened>
{
    public TOpened Opened(TOrigin origin, IExtending extending) => originAsOpened(origin, extending);
}
