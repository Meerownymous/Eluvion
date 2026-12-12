namespace Eluvion;

/// <summary>
/// A section of a chain: steps on its value, which the section runs as it was built to, finished into a
/// seed of its outcome.
/// </summary>
/// <remarks>
/// Opened on a seed — <c>.VerifiedAgainst(refusals…)</c> opens one that runs its steps only where no
/// refusal answers — and written flat, step by step, as the chain around it is. <see cref="Settled"/>
/// finishes it with the craft that carries the value to the outcome; a seed envelope takes a section
/// whose value is the outcome already and finishes it itself. What a section does with its steps is
/// its implementation's: the interface is the shape every such section shares.
/// Design rules: https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md
/// </remarks>
public interface ISection<T, TOutcome>
{
    /// <summary>This section with the given effect applied to its value.</summary>
    ISection<T, TOutcome> Effect(IEffect<T> effect);

    /// <summary>This section with the given trigger fired.</summary>
    ISection<T, TOutcome> Trigger(ITrigger trigger);

    /// <summary>This section with its value transformed by the given craft.</summary>
    ISection<TNext, TOutcome> Craft<TNext>(ICraft<T, TNext> craft);

    /// <summary>This section finished, its value carried to the outcome by the given craft.</summary>
    ISeed<TOutcome> Settled(ICraft<T, TOutcome> outcome);
}
