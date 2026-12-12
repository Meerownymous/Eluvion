using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Seed;
using OneOf;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>
/// Posts the given pictures into a timeline of the person, its caption as the post and the pictures as its photos, in
/// the order they are given. Each picture names the media type of its raw data.
/// </summary>
public sealed class TimelinePhotoPosting(
    TimelinePhotoPosting.Wish wish, IBranch branch, Func<DateTime> now, IReadOnlyList<IBlob<string>> pictures
)
    : SeedEnvelope<OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(
        new WishedPhotoPost(wish, now)
            .VerifiedAgainst(
                new UnknownTimeline(branch, wish.TimelineId),
                new NoPicture(pictures),
                new NoImage(pictures)
            )
            .Effect(
                new InBranch<Post>(branch)
            )
            .Effect(
                new PhotosInBranch(branch, pictures)
            )
            .Craft(
                new CommittedBranch<Post, NoSuchTimeline, Unacceptable>(branch)
            )
    )
{
    /// <summary>A person's wish to remember pictures with their caption in one of their timelines.</summary>
    public sealed record Wish(Guid OwnerId, Guid TimelineId, string Caption);
}
