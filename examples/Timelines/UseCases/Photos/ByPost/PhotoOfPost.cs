using Apia;
using Apia.Memory;
using Apia.Memory.Blobs;
using Apia.Memory.Store;
using Eluvion.Craft;
using OneOf;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Photos.ByPost;

/// <summary>The photo at the position of the post that was found, or <see cref="NoSuchPhoto"/> where it has none there.</summary>
public sealed class PhotoOfPost(IRecall recall, Guid postId, int position)
    : CraftEnvelope<OneOf<Post, NotFound>, OneOf<IBlob<Photo>, NoSuchPhoto>>(async _ =>
    {
        OneOf<IBlob<Photo>, NoSuchPhoto> found = new NoSuchPhoto(postId, position);
        await foreach (var photo in
            recall.Entities<PostPhoto>()
                .Matching(photo => photo.PostId == postId && photo.Position == position)
        )
            found = (
                await recall.Entities<IBlob<Photo>>()
                    .Entity(photo.PhotoId)
            ).MapT1(_ => new NoSuchPhoto(postId, position));
        return found;
    });
