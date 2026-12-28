using Apia;
using Apia.Memory;
using Apia.Query;

namespace Timelines.UseCases.Attachments.SharedQueries;

/// <summary>The attachments of the posts, as the posts hold them.</summary>
public sealed class PostAttachmentsQuery(IReadOnlyCollection<Guid> postIds) : AggregateQueryEnvelope<PostAttachment>(recall => AttachmentsOfPosts(recall, postIds.ToHashSet()))
{
    private static IAsyncEnumerable<PostAttachment> AttachmentsOfPosts(IRecall recall, HashSet<Guid> ids) =>
        recall.Entities<PostAttachment>()
            .Matching(attachment => ids.Contains(attachment.PostId));
}
