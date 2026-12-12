using Apia.Memory;
using Eluvion.Seed;
using OneOf;
using Apia.Steps;
using Timelines.UseCases.Posts.SharedQueries;
using Timelines.UseCases.Timelines;

namespace Timelines.UseCases.Posts.ByTimeline;

/// <summary>Lists the posts of a timeline of the person with their labels, newest first.</summary>
public sealed class PostsByTimeline(PostsByTimeline.Wish wish, IRecall recall)
    : SeedEnvelope<OneOf<IReadOnlyList<PostAndLabels>, NoSuchTimeline>>(
        new RecalledEntity<Timeline>(recall, wish.TimelineId)
            .VerifiedAgainst(
                new UnknownTimeline(wish.TimelineId)
            )
            .Craft(
                new LabelledPostsOfTimeline(recall, wish.TimelineId)
            )
    )
{
    /// <summary>A person's wish to read the posts of one of their timelines.</summary>
    public sealed record Wish(Guid OwnerId, Guid TimelineId);
}
