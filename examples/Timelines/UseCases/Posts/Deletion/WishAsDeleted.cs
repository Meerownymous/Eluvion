using Eluvion.Craft;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>Deletion that the wish asks for, with the id of what will be gone.</summary>
public sealed class WishAsDeleted() : CraftEnvelope<PostDeletion.Wish, Deleted>(wish =>
    new Deleted(wish.PostId)
);
