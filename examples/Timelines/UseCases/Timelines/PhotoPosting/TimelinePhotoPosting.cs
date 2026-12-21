using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Apia.Memory.Branch.Commit;
using Apia.Steps;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>The posting of pictures into a timeline of the person, in order, as the photos of one captioned post.</summary>
public sealed class TimelinePhotoPosting(
    TimelinePhotoPosting.Wish wish, IBranch branch, Func<DateTime> now, IReadOnlyList<IBlob<string>> pictures
)
    : UseCaseEnvelope<OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(
        wish.AsSeed()
            .Craft(
                new WishAsPhotoPost(now)
            ).VerifiedAgainst(
                new UnknownTimeline(branch, wish.TimelineId),
                new NoPicture(pictures),
                new NoImage(pictures)
            ).Effect(
                new InBranch<Post>(branch)
            ).Craft(
                new WithPhotoIds(pictures)
            ).Effect(
                new PhotosInBranch(branch, pictures)
            ).Effect(
                new PostPhotosInBranch(branch)
            ).Craft(new PicturedPostAsPost())
            .Craft(
                new CommittedBranch<Post, NoSuchTimeline, Unacceptable>(branch)
            )
    )
{
    /// <summary>A person's wish to remember pictures with their caption in one of their timelines.</summary>
    public sealed record Wish(Guid OwnerId, Guid TimelineId, string Caption);
}
