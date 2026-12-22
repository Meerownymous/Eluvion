using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Attachments;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>The pictures staged in the branch as the post's photos, each under its photo id.</summary>
public sealed class PhotosInBranch(IBranch branch, IReadOnlyList<IBlob<string>> pictures)
    : EffectEnvelope<PicturedPost>(async post =>
    {
        foreach (var (picture, attachmentId) in pictures.Zip(post.AttachmentIds))
            await branch.Save<IBlob<Attachment>>(
                new AsBlob<Attachment>(new Attachment(attachmentId, picture.Details()), new PictureContent(picture))
            );
    });
