using Apia;
using Apia.Memory;
using Apia.Query;

namespace Timelines.UseCases.Attachments.SharedQueries;

/// <summary>The attachments of the posts, as the posts hold them.</summary>
public sealed class PostAttachmentsQuery(IReadOnlyCollection<Guid> postIds) : AggregateQueryEnvelope<PostAttachment>(recall => PostAttachments(recall, postIds.ToHashSet()))
{
    /// <summary>The attachments of the posts, each asked of the ids at a constant cost.</summary>
    private static IAsyncEnumerable<PostAttachment> PostAttachments(IRecall recall, HashSet<Guid> ids) =>
        recall.Entities<PostAttachment>()
            .Matching(attachment => ids.Contains(attachment.PostId));
}
