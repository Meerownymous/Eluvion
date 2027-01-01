namespace Eluvion;

/// <summary>
/// Statement about a value that holds or doesn't, with a description for the message if it fails.
/// </summary>
/// <remarks>
/// Name it after what holds: <c>TotalAddsUp</c>, <c>IsPayable</c>. It only answers: <c>Validated</c> breaks the run, and
/// <c>Matching</c> selects by it. Refuse a wrong input with <c>VerifiedAgainst</c>, because <c>Validated</c> throws. The
/// design rules say where to ask a fact: <see
/// href="https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-fact-is-asked"> A fact is asked</see>.
/// </remarks>
public interface IFact<TIn>
{
    /// <summary>Whether this fact holds for the given value.</summary>
    bool Holds(TIn value);

    /// <summary>Name of this fact in a message.</summary>
    string Description();
}
