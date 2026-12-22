namespace Eluvion;

/// <summary>
/// A part of a chain that decides by itself whether its steps run, finished into a seed of its outcome.
/// </summary>
/// <remarks>
/// Open one on a seed with <c>VerifiedAgainst</c>, write its steps flat behind it, and finish with <see cref="Settled"/>.
/// A seed envelope finishes a section whose value is the outcome already.
/// The design rules show the refusals a section holds:
/// <see href="https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-refusal-is-a-case">
/// A refusal is a case</see>.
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

    /// <summary>The given part of a chain opened on this section, its steps extended as this section extends its own.</summary>
    TOpened Opened<TOpened>(IOpening<ISection<T, TOutcome>, TOpened> opening);
}
