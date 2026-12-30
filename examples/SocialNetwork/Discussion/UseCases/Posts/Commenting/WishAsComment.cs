using Eluvion.Craft;
using SocialNetwork.Discussion.UseCases.Comments;

namespace SocialNetwork.Discussion.UseCases.Posts.Commenting;

/// <summary>Comment that the wish asks for, with a new id and the current time at every yield.</summary>
public sealed class WishAsComment(Func<DateTime> now) : CraftEnvelope<PostCommenting.Wish, Comment>(wish =>
    new Comment(Guid.NewGuid(), wish.PostId, wish.AuthorId, wish.Text, now())
);
