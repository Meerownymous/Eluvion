using Apia.Memory.Branch.Commit;
using Eluvion.Craft;
using Eluvion.Refusal;
using OneOf;
using SocialNetwork.Discussion.UseCases.Comments;
using Tonga;

namespace SocialNetwork.Discussion.UseCases.Posts.Commenting;

/// <summary>Unacceptable if the comment has no text.</summary>
public sealed class BlankComment()
    : CraftEnvelope<Comment, IOptional<OneOf<Comment, NoSuch<Guid>, Unacceptable, Stale>>>(
        new ConditionalCraft<Comment, OneOf<Comment, NoSuch<Guid>, Unacceptable, Stale>>(
            comment => string.IsNullOrWhiteSpace(comment.Text),
            _ => new Unacceptable("A comment needs a text.")
        )
    );
