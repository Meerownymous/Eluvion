using Apia.Memory.Blobs;
using Apia.Memory.Branch.Commit;
using Eluvion.Craft;
using Eluvion.Refusal;
using OneOf;
using Timelines.UseCases.Posts;
using Tonga;

namespace Timelines.UseCases.Timelines.Posting;

/// <summary>Unacceptable if a link has no web address, a place has no words, or a text has neither words nor an attachment.</summary>
public sealed class UnpostableContent(IReadOnlyCollection<IBlob<string>> attachments)
    : CraftEnvelope<Post, IOptional<OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>>(
        new ConditionalCraft<Post, OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(
            post => !FitsItsKind(post, attachments.Count),
            post =>
                new Unacceptable(
                    RefusalReason(post)
                )
        )
    )
{
    private static string RefusalReason(Post post) =>
        post.Kind switch
        {
            PostKind.Link => $"A link needs a web address, and \"{post.Content}\" is none.",
            PostKind.Text => "A text needs some words or an attachment.",
            _ => "A place needs some words."
        };

    private static bool FitsItsKind(Post post, int attachmentCount) =>
        post.Kind switch
        {
            PostKind.Link => Uri.TryCreate(post.Content, UriKind.Absolute, out var address)
                && address.Scheme is "http" or "https",
            PostKind.Text => attachmentCount > 0 || !string.IsNullOrWhiteSpace(post.Content),
            _ => !string.IsNullOrWhiteSpace(post.Content)
        };
}
