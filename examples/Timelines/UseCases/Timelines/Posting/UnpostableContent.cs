using Apia.Memory.Blobs;
using Apia.Memory.Branch.Commit;
using Eluvion.Craft;
using OneOf;
using Timelines.UseCases.Posts;
using Tonga;

namespace Timelines.UseCases.Timelines.Posting;

/// <summary>Unacceptable, where a link has no web address, a place no words, or a text neither words nor an attachment.</summary>
public sealed class UnpostableContent(IReadOnlyCollection<IBlob<string>> attachments)
    : CraftEnvelope<Post, IOptional<OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>>(
        new AsCase<Post, OneOf<Post, NoSuchTimeline, Unacceptable, Stale>>(
            post => !Postable(post, attachments.Count),
            post =>
                new Unacceptable(
                    Reason(post)
                )
        )
    )
{
    /// <summary>Why the content is not what the kind remembers, in the words of the one who posts.</summary>
    private static string Reason(Post post) =>
        post.Kind switch
        {
            PostKind.Link => $"A link needs a web address, and \"{post.Content}\" is none.",
            PostKind.Text => "A text needs some words or an attachment.",
            _ => "A place needs some words."
        };

    /// <summary>Whether the content, beside so many attachments, is what the kind remembers.</summary>
    private static bool Postable(Post post, int attachmentCount) =>
        post.Kind switch
        {
            PostKind.Link => Uri.TryCreate(post.Content, UriKind.Absolute, out var address)
                && address.Scheme is "http" or "https",
            PostKind.Text => attachmentCount > 0 || !string.IsNullOrWhiteSpace(post.Content),
            _ => !string.IsNullOrWhiteSpace(post.Content)
        };
}
