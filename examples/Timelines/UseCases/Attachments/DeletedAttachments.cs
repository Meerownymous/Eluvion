using Apia;
using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Attachments.SharedQueries;

namespace Timelines.UseCases.Attachments;

/// <summary>Every attachment of the posts staged as deleted in the branch, each with its raw data.</summary>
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
