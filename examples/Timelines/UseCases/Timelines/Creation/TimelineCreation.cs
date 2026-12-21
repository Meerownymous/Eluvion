using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Apia.Steps;

namespace Timelines.UseCases.Timelines.Creation;

/// <summary>The creation of a timeline for a person, who may have any number of them.</summary>
public sealed class TimelineCreation(IBranch branch)
    : UseCaseEnvelope<TimelineCreation.Wish, OneOf<Timeline, Unacceptable, Stale>>(seed =>
        seed
            .Craft(new WishAsTimeline())
            .VerifiedAgainst(
                new UntitledTimeline()
            ).Effect(
                new InBranch<Timeline>(branch)
            ).Craft(
                new CommittedBranch<Timeline, Unacceptable>(branch)
            )
    )
{
    /// <summary>A person's wish for a new timeline of the given title.</summary>
    public sealed record Wish(Guid OwnerId, string Title);
}
