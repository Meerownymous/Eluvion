using Apia;
using Apia.Memory;
using Apia.Memory.Blobs;
using Apia.Memory.Store;
using Eluvion.Craft;
using OneOf;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Photos.ByPost;

/// <summary>The photo kept under the post that was found, or <see cref="NoSuchPhoto"/> where it has none.</summary>
public sealed class PhotoOfPost(IRecall recall, Guid postId)
    : CraftEnvelope<OneOf<Post, NotFound>, OneOf<AsBlob<Photo>, NoSuchPhoto>>(async _ =>
        (await recall.Entity<AsBlob<Photo>>(postId)).Match(
            OneOf<AsBlob<Photo>, NoSuchPhoto>.FromT0,
            _ => new NoSuchPhoto(postId)
        )
    );
