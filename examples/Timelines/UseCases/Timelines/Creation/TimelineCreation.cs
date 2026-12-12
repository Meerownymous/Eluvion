using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using Apia.Steps;

namespace Timelines.UseCases.Timelines.Creation;

/// <summary>Gives a person a new timeline; any number of timelines per person is possible.</summary>
public sealed class TimelineCreation(TimelineCreation.Wish wish, IBranch branch)
    : SeedEnvelope<OneOf<Timeline, Unacceptable, Stale>>(
        new WishedTimeline(wish)
            .VerifiedAgainst(
                new UntitledTimeline(wish)
            )
            .Effect(
                new InBranch<Timeline>(branch)
            )
            .Craft(
                new CommittedBranch<Timeline, Unacceptable>(branch)
            )
    )
{
    /// <summary>A person's wish for a new timeline of the given title.</summary>
    public sealed record Wish(Guid OwnerId, string Title);
}
