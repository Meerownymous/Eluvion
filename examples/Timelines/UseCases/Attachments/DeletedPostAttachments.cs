using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Effect;
using Timelines.UseCases.Attachments.SharedQueries;

namespace Timelines.UseCases.Attachments;

/// <summary>Every attachment of the posts staged as deleted in the branch, its raw data left alone.</summary>
public sealed class DeletedPostAttachments<TValue>(IBranch branch, Func<TValue, IReadOnlyCollection<Guid>> valueAsPostIds) : EffectEnvelope<TValue>(
    new DeletedEntities<TValue, PostAttachment>(
        branch,
        value =>
            branch.Aggregate(
                new PostAttachmentIdsQuery(
                    valueAsPostIds(value)
                )
            )
    )
);
