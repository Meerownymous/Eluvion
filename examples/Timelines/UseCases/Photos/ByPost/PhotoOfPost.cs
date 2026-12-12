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
    : CraftEnvelope<OneOf<Post, NotFound>, OneOf<AsBlob<Photo>, NoSuchPhoto>>(async _ =>
    {
        await foreach (var photo in recall.Matching<PostPhoto>(photo => photo.PostId == postId && photo.Position == position))
            return (await recall.Entity<AsBlob<Photo>>(photo.PhotoId))
                .MapT1(_ => new NoSuchPhoto(postId, position));
        return new NoSuchPhoto(postId, position);
    });
