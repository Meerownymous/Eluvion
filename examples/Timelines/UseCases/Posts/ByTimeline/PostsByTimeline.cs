using Apia.Memory;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Timelines.UseCases.Timelines;
using Timelines.UseCases.Posts.SharedQueries;

namespace Timelines.UseCases.Posts.ByTimeline;

/// <summary>The posts of a timeline of the person, with their labels, newest first.</summary>
public sealed class PostsByTimeline(IRecall recall)
    : UseCaseEnvelope<PostsByTimeline.Wish, OneOf<IReadOnlyList<PostAndLabels>, NoSuchTimeline>>(seed =>
        seed
            .VerifiedAgainst(
                new UnknownTimeline(recall)
            ).Craft(
                new LabelledPostsOfTimeline(recall)
            )
    )
{
    /// <summary>A person's wish to read the posts of one of their timelines.</summary>
    public sealed record Wish(Guid OwnerId, Guid TimelineId);
}
