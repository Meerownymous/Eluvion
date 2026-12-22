using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>
/// The pictures staged in the branch as the post's photos, each under a new id at every yield, with the post's photo
/// that places it.
/// </summary>
public sealed class PhotosInBranch(IBranch branch, IReadOnlyList<IBlob<string>> pictures) : EffectEnvelope<Post>(async post =>
{
    foreach (var (picture, position) in pictures.Select((picture, position) => (picture, position)))
    {
        var photoId = Guid.NewGuid();
        await branch.Save<IBlob<Photo>>(
            new AsBlob<Photo>(
                new Photo(photoId, picture.Details()),
                new PictureContent(picture)
            )
        );
        await branch.Save(
            new PostPhoto(photoId, post.PostId, position)
        );
    }
});
