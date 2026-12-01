namespace Eluvion;

/// <summary>
/// A statement about a value that holds or does not, asked rather than stored. It describes
/// itself, so that a step breaking on it can say which statement failed.
/// </summary>
/// <remarks>
/// Name an implementation after the state it asserts — <c>TitleGiven</c>, <c>WithinCreditLimit</c>,
/// <c>KnownAuthor</c> — never <c>IsValid</c> or <c>CheckTitle</c>. A fact only answers: it writes
/// nothing and breaks nothing, which is <see cref="Effect.Validated{T}"/>'s part. Where the
/// statement is not about the value but about the world, a <c>Func&lt;bool&gt;</c> handed to a
/// branching step is that fact already.
/// Design rules: https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md
/// </remarks>
public interface IFact<TIn>
{
    /// <summary>Whether this fact holds for the given value.</summary>
    bool Holds(TIn ipt);

    /// <summary>What this fact is called where a message has to name it.</summary>
    string Description();
}
