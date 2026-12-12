using Apia.Memory.Branch.Commit;
using Eluvion.Seed;
using OneOf;
using SocialNetwork.Discussion.UseCases.Comments;
using SocialNetwork.UseCases;

namespace SocialNetwork.Discussion.UseCases.Posts.Commenting;

/// <summary>Unacceptable, where the wish has no text to comment with.</summary>
public sealed class BlankComment(PostCommenting.Wish wish)
    : CaseEnvelope<OneOf<Comment, NoSuchPost, Unacceptable, Stale>>(
        () => string.IsNullOrWhiteSpace(wish.Text),
        new Unacceptable("A comment needs a text.")
    );
