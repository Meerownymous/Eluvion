using Apia.Memory;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Timelines.UseCases.Posts.SharedQueries;
using Timelines.UseCases.Timelines;
using Tonga;

namespace Timelines.UseCases.Posts.ByTimeline;

/// <summary>Posts in a person's timeline, with their labels, newest first.</summary>
public sealed class PostsByTimeline(IRecall recall)
    : UseCaseEnvelope<PostsByTimeline.Wish, OneOf<IReadOnlyList<PostAndLabels>, NoSuchTimeline>>(seed =>
        seed
            .VerifiedAgainst(new UnknownTimeline(recall))
            .Craft(new LabelledPostsOfTimeline(recall))
    )
{
    /// <summary>Wish of a person to read the posts in one of their timelines.</summary>
    public sealed record Wish(Guid OwnerId, Guid TimelineId);
}
