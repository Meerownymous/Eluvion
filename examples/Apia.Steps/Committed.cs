using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Eluvion.Craft;
using OneOf;

namespace Apia.Steps;

/// <summary>The value once the changes staged in the branch are committed, or <see cref="Stale"/> where the commit wrote nothing.</summary>
public sealed class Committed<T>(IBranch branch) : CraftEnvelope<T, OneOf<T, Stale>>(async value =>
    (await branch.Commit())
        .Match(
            _ => OneOf<T, Stale>.FromT0(value),
            OneOf<T, Stale>.FromT1
        )
);
