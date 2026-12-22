namespace Eluvion;

/// <summary>
/// A statement about a value that holds or does not, with a description for the message where it fails.
/// </summary>
/// <remarks>
/// Name it for what holds: <c>TitleGiven</c>, <c>IsPayable</c>. It answers alone: <c>Validated</c> breaks the run, and
/// <c>Matching</c> selects by it.
/// The design rules say where a fact is asked:
/// <see href="https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-fact-is-asked">
/// A fact is asked</see>.
/// </remarks>
public interface IFact<TIn>
{
    /// <summary>Whether this fact holds for the given value.</summary>
    bool Holds(TIn value);

    /// <summary>What this fact is called where a message has to name it.</summary>
    string Description();
}
