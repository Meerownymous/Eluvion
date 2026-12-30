using Apia;
using Apia.Memory;
using Apia.Memory.Blobs;
using Eluvion.Craft;
using OneOf;

namespace Timelines.UseCases.Attachments.ByPost;

/// <summary>Attachment at the position in the wish, or <see cref="NoSuchAttachment"/> if the post has none there.</summary>
public sealed class AttachmentOfPost(IRecall recall)
    : CraftEnvelope<AttachmentByPost.Wish, OneOf<IBlob<Attachment>, NoSuchAttachment>>(async wish =>
    {
        OneOf<IBlob<Attachment>, NoSuchAttachment> found = new NoSuchAttachment(wish.PostId, wish.Position);
        await foreach (var attachment in
            recall.Entities<PostAttachment>()
                .Matching(attachment => attachment.PostId == wish.PostId && attachment.Position == wish.Position)
        )
            found = (
                await recall.Entities<IBlob<Attachment>>()
                    .Entity(attachment.AttachmentId)
            ).MapT1(_ => new NoSuchAttachment(wish.PostId, wish.Position));
        return found;
    });
