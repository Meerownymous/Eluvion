using Apia.Memory.Branch.Commit;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.Discussion.UseCases.Comments;
using SocialNetwork.UseCases;
using Tonga;

namespace SocialNetwork.Discussion.UseCases.Posts.Commenting;

/// <summary>Unacceptable, where the comment has no text.</summary>
public sealed class BlankComment()
    : CraftEnvelope<Comment, IOptional<OneOf<Comment, NoSuchPost, Unacceptable, Stale>>>(
        new ConditionalCraft<Comment, OneOf<Comment, NoSuchPost, Unacceptable, Stale>>(
            comment => string.IsNullOrWhiteSpace(comment.Text),
            _ => new Unacceptable("A comment needs a text.")
        )
    );
