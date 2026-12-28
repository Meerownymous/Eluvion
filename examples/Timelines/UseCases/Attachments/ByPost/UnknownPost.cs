using Apia;
using Apia.Memory;
using Apia.Memory.Blobs;
using Apia.Steps;
using Eluvion.Craft;
using OneOf;
using Timelines.UseCases.Posts;
using Tonga;

namespace Timelines.UseCases.Attachments.ByPost;

/// <summary>NoSuchAttachment, where the recall holds no post under the id wished for.</summary>
public sealed class UnknownPost(IRecall recall)
    : CraftEnvelope<AttachmentByPost.Wish, IOptional<OneOf<IBlob<Attachment>, NoSuchAttachment>>>(
        new ConditionalCraft<AttachmentByPost.Wish, OneOf<IBlob<Attachment>, NoSuchAttachment>>(
            async wish =>
                new Missing<Post>()
                    .Holds(
                        await recall.Entities<Post>()
                            .Entity(wish.PostId)
                    ),
            wish => new NoSuchAttachment(wish.PostId, wish.Position)
        )
    );
