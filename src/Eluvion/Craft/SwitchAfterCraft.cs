using Tonga;

namespace Eluvion.Craft;

/// <summary>A craft with its output crafted further by the first case that answers for it, and by another craft where none does.</summary>
public sealed class SwitchAfterCraft<TIn, TMid, TOut>(
    ICraft<TIn, TMid> origin,
    IEnumerable<ICraft<TMid, IOptional<TOut>>> cases,
    ICraft<TMid, TOut> otherwise
) : CraftEnvelope<TIn, TOut>(
    origin.Craft(
        new CraftSwitch<TMid, TOut>(cases, otherwise)
    )
);
