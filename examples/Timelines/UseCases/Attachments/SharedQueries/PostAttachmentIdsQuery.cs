using Apia;
using Apia.Query;

namespace Timelines.UseCases.Attachments.SharedQueries;

/// <summary>The ids of the attachments of the posts.</summary>
public sealed class PostAttachmentIdsQuery(IReadOnlyCollection<Guid> postIds) : AggregateQueryEnvelope<Guid>(recall =>
    recall.Aggregate(new PostAttachmentsQuery(postIds))
        .Select(attachment => attachment.AttachmentId)
);
