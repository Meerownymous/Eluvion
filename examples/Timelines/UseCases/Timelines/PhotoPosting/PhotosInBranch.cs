using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>The pictures staged in the branch as the photos of the post, each at its position.</summary>
public sealed class PhotosInBranch(IBranch branch, IReadOnlyList<IBlob<string>> pictures) : EffectEnvelope<Post>(async post =>
{
    foreach (var (picture, position) in pictures.Select((picture, position) => (picture, position)))
        await branch.Save(
            new AsBlob<Photo>(
                new Photo(post.PostId, position, picture.Details()),
                new PictureContent(picture)
            )
        );
});
