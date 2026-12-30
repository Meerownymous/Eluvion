using Apia.Memory;
using Apia.Memory.Blobs;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Tonga;

namespace Timelines.UseCases.Attachments.ByPost;

/// <summary>Attachment of a person's post, with a stream of its raw data.</summary>
public sealed class AttachmentByPost(IRecall recall)
    : UseCaseEnvelope<AttachmentByPost.Wish, OneOf<IBlob<Attachment>, NoSuchAttachment>>(seed =>
        seed
            .VerifiedAgainst(new UnknownPost(recall))
            .Craft(new AttachmentOfPost(recall))
    )
{
    /// <summary>Wish of a person to see one attachment of their post by its position, counted from zero.</summary>
    public sealed record Wish(Guid OwnerId, Guid PostId, int Position);
}
