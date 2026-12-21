using Apia.Memory;
using Apia.Memory.Blobs;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;

namespace Timelines.UseCases.Photos.ByPost;

/// <summary>A photo of a post of the person, with a stream of its picture.</summary>
public sealed class PhotoByPost(IRecall recall)
    : UseCaseEnvelope<PhotoByPost.Wish, OneOf<IBlob<Photo>, NoSuchPhoto>>(seed =>
        seed
            .VerifiedAgainst(
                new UnknownPost(recall)
            ).Craft(
                new PhotoOfPost(recall)
            )
    )
{
    /// <summary>A person's wish to see the picture at a position, from nought, of one of their photo posts.</summary>
    public sealed record Wish(Guid OwnerId, Guid PostId, int Position);
}
