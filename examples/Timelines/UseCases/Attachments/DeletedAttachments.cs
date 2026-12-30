using Apia;
using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Attachments.SharedQueries;

namespace Timelines.UseCases.Attachments;

/// <summary>Effect that stages the deletion of all attachments of the posts, including their raw data.</summary>
public sealed class DeletedAttachments<TValue>(IBranch branch, Func<TValue, IReadOnlyCollection<Guid>> valueAsPostIds) : EffectEnvelope<TValue>(async value =>
{
    await foreach (var attachment in
        branch.Aggregate(
            new PostAttachmentsQuery(
                valueAsPostIds(value)
            )
        )
    )
    {
        await branch.Delete<IBlob<Attachment>>(attachment.AttachmentId);
        await branch.Delete<PostAttachment>(attachment.AttachmentId);
    }
});
