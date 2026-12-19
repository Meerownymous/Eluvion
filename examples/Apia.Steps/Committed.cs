using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Eluvion.Craft;
using OneOf;

namespace Apia.Steps;

/// <summary>
/// The value once the changes staged in the branch are committed, or the given answer where another run took the same
/// thing first.
/// </summary>
public sealed class Committed<T, TRefusal, TTaken>(IBranch branch, TTaken taken)
    : CraftEnvelope<T, OneOf<T, TRefusal, TTaken>>(async value =>
        (await branch.Commit())
            .Match(
                _ => OneOf<T, TRefusal, TTaken>.FromT0(value),
                _ => OneOf<T, TRefusal, TTaken>.FromT2(taken)
            )
    );

/// <summary>
/// The value once the changes staged in the branch are committed, or the given answer where another run took the same
/// thing first.
/// </summary>
public sealed class Committed<T, TRefusal, TOtherRefusal, TTaken>(IBranch branch, TTaken taken)
    : CraftEnvelope<T, OneOf<T, TRefusal, TOtherRefusal, TTaken>>(async value =>
        (await branch.Commit())
            .Match(
                _ => OneOf<T, TRefusal, TOtherRefusal, TTaken>.FromT0(value),
                _ => OneOf<T, TRefusal, TOtherRefusal, TTaken>.FromT3(taken)
            )
    );
