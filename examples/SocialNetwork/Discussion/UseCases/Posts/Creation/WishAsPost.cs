using Eluvion.Craft;

namespace SocialNetwork.Discussion.UseCases.Posts.Creation;

/// <summary>Post that the wish asks for, with a new id and the current time at every yield.</summary>
public sealed class WishAsPost(Func<DateTime> now) : CraftEnvelope<PostCreation.Wish, Post>(wish =>
    new Post(Guid.NewGuid(), wish.AuthorId, wish.Text, now())
);
