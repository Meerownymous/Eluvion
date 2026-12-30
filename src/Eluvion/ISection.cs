namespace Eluvion;

/// <summary>
/// Part of a chain that decides for itself whether its steps run, and turns into a seed of its outcome when finished.
/// </summary>
/// <remarks>
/// Open one on a seed with <c>VerifiedAgainst</c>, write its steps after it without nesting, and finish with <see
/// cref="Settled"/>. If the value is already the outcome, a seed envelope finishes the section for you. The design rules
/// show the refusals of a section: <see
/// href="https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-refusal-is-a-case"> A refusal is a
/// case</see>.
/// </remarks>
public interface ISection<T, TOutcome>
{
    /// <summary>This section, followed by the given effect on its value.</summary>
    ISection<T, TOutcome> Effect(IEffect<T> effect);

    /// <summary>This section, followed by the given trigger.</summary>
    ISection<T, TOutcome> Trigger(ITrigger trigger);

    /// <summary>This section, with its value transformed by the given craft.</summary>
    ISection<TNext, TOutcome> Craft<TNext>(ICraft<T, TNext> craft);

    /// <summary>This section, finished, with its value turned into the outcome by the given craft.</summary>
    ISeed<TOutcome> Settled(ICraft<T, TOutcome> outcome);

    /// <summary>The given part of a chain, opened on this section, with its steps extended the way this section extends its own.</summary>
    TOpened Opened<TOpened>(IOpening<ISection<T, TOutcome>, TOpened> opening);
}
