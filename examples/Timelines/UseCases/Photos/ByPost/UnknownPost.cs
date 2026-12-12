using Apia.Memory.Blobs;
using Apia.Memory.Store;
using Eluvion.Craft;
using OneOf;
using Apia.Steps;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Photos.ByPost;

/// <summary>NoSuchPhoto, where the recall found no post under the id.</summary>
public sealed class UnknownPost(Guid postId, int position)
    : CaseEnvelope<OneOf<Post, NotFound>, OneOf<AsBlob<Photo>, NoSuchPhoto>>(
        new Missing<Post>(),
        new NoSuchPhoto(postId, position)
    );
