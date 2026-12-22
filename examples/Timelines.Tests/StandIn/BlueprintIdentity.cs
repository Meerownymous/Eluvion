using Apia.Identity;
using Apia.Memory.Blobs;
using Apia.StandIn;
using Timelines.UseCases.Attachments;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Tags;
using Timelines.UseCases.Timelines;

namespace Timelines.Tests.StandIn;

/// <summary>The identity of every entity of Timelines, as its blueprint names it.</summary>
public sealed class BlueprintIdentity() : IdentityEnvelope<object>(
    new EmptyIdentity()
        .With<Timeline>(new TimelineIdentity().Of)
        .With<Post>(new PostIdentity().Of)
        .With<Tag>(new TagIdentity().Of)
        .With<PostAttachment>(new PostAttachmentIdentity().Of)
        .With<IBlob<Attachment>>(attachment =>
            new AttachmentIdentity()
                .Of(attachment.Details())
        )
);
