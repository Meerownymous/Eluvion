using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Photos;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>The pictures staged in the branch as the post's photos, each under its photo id.</summary>
public sealed class PhotosInBranch(IBranch branch, IReadOnlyList<IBlob<string>> pictures)
    : EffectEnvelope<PicturedPost>(async post =>
    {
        foreach (var (picture, photoId) in pictures.Zip(post.PhotoIds))
            await branch.Save<IBlob<Photo>>(
                new AsBlob<Photo>(
                    new Photo(photoId, picture.Details()),
                    new PictureContent(picture)
                )
            );
    });
