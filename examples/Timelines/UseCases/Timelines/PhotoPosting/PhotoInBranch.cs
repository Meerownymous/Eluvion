using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>The picture staged in the branch as the photo of the post, under the post's id.</summary>
public sealed class PhotoInBranch(IBranch branch, string mediaType, IContent picture) : EffectEnvelope<Post>(post =>
    branch.Save(
        new AsBlob<Photo>(
            new Photo(post.PostId, mediaType),
            picture
        )
    )
);
