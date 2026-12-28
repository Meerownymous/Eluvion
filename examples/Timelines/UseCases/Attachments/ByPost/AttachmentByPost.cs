using Apia.Memory;
using Apia.Memory.Blobs;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Tonga;

namespace Timelines.UseCases.Attachments.ByPost;

/// <summary>An attachment of a post of the person, with a stream of its raw data.</summary>
public sealed class AttachmentByPost(IRecall recall)
    : UseCaseEnvelope<AttachmentByPost.Wish, OneOf<IBlob<Attachment>, NoSuchAttachment>>(seed =>
        seed
            .VerifiedAgainst(new UnknownPost(recall))
            .Craft(new AttachmentOfPost(recall))
    )
{
    /// <summary>A person's wish to see the attachment at a position, from nought, of one of their posts.</summary>
    public sealed record Wish(Guid OwnerId, Guid PostId, int Position);
}
