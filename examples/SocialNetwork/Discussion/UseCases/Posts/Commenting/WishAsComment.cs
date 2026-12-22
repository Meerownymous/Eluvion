using Eluvion.Craft;
using SocialNetwork.Discussion.UseCases.Comments;

namespace SocialNetwork.Discussion.UseCases.Posts.Commenting;

/// <summary>The comment the wish asks for, under an id of its own and written at the moment of every yield.</summary>
public sealed class WishAsComment(Func<DateTime> now) : CraftEnvelope<PostCommenting.Wish, Comment>(wish =>
    new Comment(Guid.NewGuid(), wish.PostId, wish.AuthorId, wish.Text, now())
);
