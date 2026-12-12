using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Eluvion.Craft;
using OneOf;

namespace Apia.Steps;

/// <summary>
/// The value once the changes staged in the branch are committed, or the given outcome where the commit is stale:
/// another run committed first what this one read as free.
/// </summary>
public sealed class CommittedFirst<T, TRefusal, TRaced>(IBranch branch, TRaced raced)
    : CraftEnvelope<T, OneOf<T, TRefusal, TRaced>>(async value =>
        (await branch.Commit()).Match(
            _ => OneOf<T, TRefusal, TRaced>.FromT0(value),
            _ => OneOf<T, TRefusal, TRaced>.FromT2(raced)
        )
    );

/// <summary>
/// The value once the changes staged in the branch are committed, or the given outcome where the commit is stale:
/// another run committed first what this one read as free.
/// </summary>
public sealed class CommittedFirst<T, TRefusal, TOtherRefusal, TRaced>(IBranch branch, TRaced raced)
    : CraftEnvelope<T, OneOf<T, TRefusal, TOtherRefusal, TRaced>>(async value =>
        (await branch.Commit()).Match(
            _ => OneOf<T, TRefusal, TOtherRefusal, TRaced>.FromT0(value),
            _ => OneOf<T, TRefusal, TOtherRefusal, TRaced>.FromT3(raced)
        )
    );
