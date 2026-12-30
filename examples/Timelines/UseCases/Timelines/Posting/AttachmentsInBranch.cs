using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Attachments;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.Posting;

/// <summary>Effect that stages the attachments in the branch, each with its raw data and its position on the post.</summary>
public sealed class AttachmentsInBranch(IBranch branch, IReadOnlyList<IBlob<string>> attachments) : EffectEnvelope<Post>(async post =>
{
    foreach (var (position, attachment) in attachments.Index())
    {
        var attachmentId = new AttachmentPositionIdentity()
            .Of((post.PostId, position));
        await branch.Save<IBlob<Attachment>>(new AttachmentBlob(attachmentId, attachment));
        await branch.Save(new PostAttachment(attachmentId, post.PostId, position));
    }
});
