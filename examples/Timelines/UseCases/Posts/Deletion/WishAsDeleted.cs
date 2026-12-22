using Eluvion.Craft;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>The deletion the wish asks for, naming what goes.</summary>
public sealed class WishAsDeleted() : CraftEnvelope<PostDeletion.Wish, Deleted>(wish =>
    new Deleted(wish.PostId)
);
