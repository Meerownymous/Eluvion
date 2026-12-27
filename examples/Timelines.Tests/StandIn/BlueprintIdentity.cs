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
        .Joined<Timeline>(new TimelineIdentity().Of)
        .Joined<Post>(new PostIdentity().Of)
        .Joined<Tag>(new TagIdentity().Of)
        .Joined<PostAttachment>(new PostAttachmentIdentity().Of)
        .Joined<IBlob<Attachment>>(attachment =>
            new AttachmentIdentity()
                .Of(attachment.Details())
        )
);
