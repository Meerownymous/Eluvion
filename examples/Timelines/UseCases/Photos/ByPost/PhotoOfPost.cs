using Apia;
using Apia.Memory;
using Apia.Memory.Blobs;
using Eluvion.Craft;
using OneOf;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Photos.ByPost;

/// <summary>The photo at the position wished for of the post, or <see cref="NoSuchPhoto"/> where it has none there.</summary>
public sealed class PhotoOfPost(IRecall recall)
    : CraftEnvelope<PhotoByPost.Wish, OneOf<IBlob<Photo>, NoSuchPhoto>>(async wish =>
    {
        OneOf<IBlob<Photo>, NoSuchPhoto> found = new NoSuchPhoto(wish.PostId, wish.Position);
        await foreach (var photo in
            recall.Entities<PostPhoto>()
                .Matching(photo => photo.PostId == wish.PostId && photo.Position == wish.Position)
        )
            found = (
                await recall.Entities<IBlob<Photo>>()
                    .Entity(photo.PhotoId)
            ).MapT1(_ => new NoSuchPhoto(wish.PostId, wish.Position));
        return found;
    });
