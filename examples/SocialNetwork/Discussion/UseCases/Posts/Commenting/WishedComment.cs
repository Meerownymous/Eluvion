using Eluvion.Seed;
using SocialNetwork.Discussion.UseCases.Comments;

namespace SocialNetwork.Discussion.UseCases.Posts.Commenting;

/// <summary>The comment the wish asks for, under an id of its own and written at the moment of every yield.</summary>
public sealed class WishedComment(PostCommenting.Wish wish, Func<DateTime> now) : SeedEnvelope<Comment>(() =>
    Task.FromResult(
        new Comment(Guid.NewGuid(), wish.PostId, wish.AuthorId, wish.Text, now())
    )
);
