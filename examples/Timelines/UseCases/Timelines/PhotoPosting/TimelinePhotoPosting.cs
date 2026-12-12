using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using Timelines.Memory;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>Posts the given picture into a timeline of the person, its caption as the post and the picture as the photo of that post.</summary>
public sealed class TimelinePhotoPosting(
    TimelinePhotoPosting.Wish wish, IBranch branch, Func<DateTime> now, IContent picture
)
    : SeedEnvelope<OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(
        new WishedPhotoPost(wish, now)
            .VerifiedAgainst(new UnknownTimeline(branch, wish.TimelineId), new NoImage(wish))
            .Effect(new InBranch<Post>(branch))
            .Effect(new PhotoInBranch(branch, wish.MediaType, picture))
            .Craft(new CommittedChanges<Post, NoSuchTimeline, Unacceptable>(branch))
    )
{
    /// <summary>A person's wish to remember a picture with its caption in one of their timelines.</summary>
    public sealed record Wish(Guid OwnerId, Guid TimelineId, string Caption, string MediaType);
}
