using Apia.Memory.Blobs;
using Apia.StandIn.Planting;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Attachments;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Timelines.Posting;

namespace Timelines.Tests.Scenarios;

/// <summary>JPEG photo of a post, with its id, its position and a text as its raw data.</summary>
public sealed class BelongingAttachment(Guid attachmentId, int position, string raw)
    : BelongingEnvelope<Post>(post =>
        new Scenario(
            new PlantableEntity<PostAttachment>(new PostAttachment(attachmentId, post.PostId, position)),
            new PlantableEntity<IBlob<Attachment>>(
                new AttachmentBlob(attachmentId, new JpegBlob(raw))
            )
        )
    );
