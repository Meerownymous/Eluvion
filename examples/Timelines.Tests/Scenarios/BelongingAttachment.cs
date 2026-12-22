using Apia.Memory.Blobs;
using Apia.StandIn.Seeding;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Attachments;
using Timelines.UseCases.Posts;

namespace Timelines.Tests.Scenarios;

/// <summary>A JPEG photo under the given id, at a position of the post it belongs to, whose raw data is the text.</summary>
public sealed class BelongingAttachment(Guid attachmentId, int position, string raw)
    : BelongingEnvelope<Post>(post =>
        new Scenario(
            new Seed<PostAttachment>(new PostAttachment(attachmentId, post.PostId, position)),
            new Seed<IBlob<Attachment>>(
                new AsBlob<Attachment>(new Attachment(attachmentId, AttachmentKind.Photo, "image/jpeg"), new TextContent(raw))
            )
        )
    );
