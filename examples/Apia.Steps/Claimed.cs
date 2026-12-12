using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Eluvion.Craft;
using OneOf;

namespace Apia.Steps;

/// <summary>
/// Commits the branch and passes the value on. Where another run took the same thing first, it gives the given answer
/// instead.
/// </summary>
public sealed class Claimed<T, TRefusal, TTaken>(IBranch branch, TTaken taken)
    : CraftEnvelope<T, OneOf<T, TRefusal, TTaken>>(async value =>
        (await branch.Commit())
            .Match(
                _ => OneOf<T, TRefusal, TTaken>.FromT0(value),
                _ => OneOf<T, TRefusal, TTaken>.FromT2(taken)
            )
    );

/// <summary>
/// Commits the branch and passes the value on. Where another run took the same thing first, it gives the given answer
/// instead.
/// </summary>
public sealed class Claimed<T, TRefusal, TOtherRefusal, TTaken>(IBranch branch, TTaken taken)
    : CraftEnvelope<T, OneOf<T, TRefusal, TOtherRefusal, TTaken>>(async value =>
        (await branch.Commit())
            .Match(
                _ => OneOf<T, TRefusal, TOtherRefusal, TTaken>.FromT0(value),
                _ => OneOf<T, TRefusal, TOtherRefusal, TTaken>.FromT3(taken)
            )
    );
