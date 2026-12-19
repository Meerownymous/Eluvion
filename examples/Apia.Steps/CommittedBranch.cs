using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Eluvion.Craft;
using OneOf;

namespace Apia.Steps;

/// <summary>The value once the changes staged in the branch are committed, or <see cref="Stale"/> where the commit wrote nothing.</summary>
public sealed class CommittedBranch<T, TRefusal>(IBranch branch) : CraftEnvelope<T, OneOf<T, TRefusal, Stale>>(async value =>
    (await branch.Commit())
        .Match(
            _ => OneOf<T, TRefusal, Stale>.FromT0(value),
            OneOf<T, TRefusal, Stale>.FromT2
        )
);

/// <summary>The value once the changes staged in the branch are committed, or <see cref="Stale"/> where the commit wrote nothing.</summary>
public sealed class CommittedBranch<T, TRefusal, TOtherRefusal>(IBranch branch)
    : CraftEnvelope<T, OneOf<T, TRefusal, TOtherRefusal, Stale>>(async value =>
        (await branch.Commit())
            .Match(
                _ => OneOf<T, TRefusal, TOtherRefusal, Stale>.FromT0(value),
                OneOf<T, TRefusal, TOtherRefusal, Stale>.FromT3
            )
    );
