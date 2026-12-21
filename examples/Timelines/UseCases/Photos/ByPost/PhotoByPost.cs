using Apia.Memory;
using Apia.Memory.Blobs;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Apia.Steps;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Photos.ByPost;

/// <summary>A photo of a post of the person, with a stream of its picture.</summary>
public sealed class PhotoByPost(PhotoByPost.Wish wish, IRecall recall)
    : UseCaseEnvelope<OneOf<IBlob<Photo>, NoSuchPhoto>>(
        new RecalledEntity<Post>(recall, wish.PostId)
            .VerifiedAgainst(
                new UnknownPost(wish.PostId, wish.Position)
            ).Craft(
                new PhotoOfPost(recall, wish.PostId, wish.Position)
            )
    )
{
    /// <summary>A person's wish to see the picture at a position, from nought, of one of their photo posts.</summary>
    public sealed record Wish(Guid OwnerId, Guid PostId, int Position);
}
