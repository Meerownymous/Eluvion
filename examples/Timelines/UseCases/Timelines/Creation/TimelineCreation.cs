using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Refusal;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Tonga;

namespace Timelines.UseCases.Timelines.Creation;

/// <summary>Use case that creates a timeline for a person, who may have any number of them.</summary>
public sealed class TimelineCreation(IBranch branch)
    : UseCaseEnvelope<TimelineCreation.Wish, OneOf<Timeline, Unacceptable, Stale>>(seed =>
        seed
            .Craft(new WishAsTimeline())
            .VerifiedAgainst(new UntitledTimeline())
            .Effect(new InBranch<Timeline>(branch))
            .Craft(new CommittedBranch<Timeline, Unacceptable>(branch))
    )
{
    /// <summary>Wish of a person for a new timeline with this title.</summary>
    public sealed record Wish(Guid OwnerId, string Title);
}
