using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Attachments;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>The post's photos staged in the branch, each at its position on the post.</summary>
public sealed class PostPhotosInBranch(IBranch branch) : EffectEnvelope<PicturedPost>(async post =>
{
    foreach (var (attachmentId, position) in post.AttachmentIds.Select((attachmentId, position) => (attachmentId, position)))
        await branch.Save(new PostAttachment(attachmentId, post.Post.PostId, position));
});
