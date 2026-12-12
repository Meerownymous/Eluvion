using Apia.Memory;
using Apia.Memory.Blobs;
using Eluvion.Seed;
using OneOf;
using Timelines.Memory;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Photos.ByPost;

/// <summary>Hands out the photo of a post of the person, which streams its picture.</summary>
public sealed class PhotoByPost(PhotoByPost.Wish wish, IRecall recall)
    : SeedEnvelope<OneOf<AsBlob<Photo>, NoSuchPhoto>>(
        new RecalledEntity<Post>(recall, wish.PostId)
            .VerifiedAgainst(new UnknownPost(wish.PostId))
            .Craft(new PhotoOfPost(recall, wish.PostId))
    )
{
    /// <summary>A person's wish to see the picture of one of their photo posts.</summary>
    public sealed record Wish(Guid OwnerId, Guid PostId);
}
