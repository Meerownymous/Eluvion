using Apia.Identity;
using Apia.Memory.Blobs;
using Apia.StandIn;
using Timelines.UseCases.Attachments;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Tags;
using Timelines.UseCases.Timelines;

namespace Timelines.Tests.StandIn;

/// <summary>Identity of every entity in Timelines, as defined in its blueprint.</summary>
public sealed class BlueprintIdentity() : IdentityEnvelope<object>(
    new EmptyIdentity()
        .Joined<Timeline>(new TimelineIdentity().Of)
        .Joined<Post>(new PostIdentity().Of)
        .Joined<Tag>(new TagIdentity().Of)
        .Joined<PostAttachment>(new PostAttachmentIdentity().Of)
        .Joined<IBlob<Attachment>>(attachment =>
            new AttachmentIdentity()
                .Of(attachment.Details())
        )
);
