using Apia;
using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Effect;
using Timelines.UseCases.Attachments.SharedQueries;

namespace Timelines.UseCases.Attachments;

/// <summary>The raw data of every attachment of the posts staged as deleted in the branch, found through the posts' attachments.</summary>
public sealed class DeletedAttachmentBlobs<TValue>(IBranch branch, Func<TValue, IReadOnlyCollection<Guid>> valueAsPostIds) : EffectEnvelope<TValue>(
    new DeletedEntities<TValue, IBlob<Attachment>>(
        branch,
        value =>
            branch.Aggregate(
                new PostAttachmentIdsQuery(
                    valueAsPostIds(value)
                )
            )
    )
);
