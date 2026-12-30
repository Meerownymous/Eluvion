using Eluvion.Craft;
using Timelines.UseCases.Tags;

namespace Timelines.UseCases.Posts.Tagging;

/// <summary>Tag that the wish asks for, with an id made from its post and label.</summary>
public sealed class WishAsTag() : CraftEnvelope<PostTagging.Wish, Tag>(wish =>
    new Tag(
        new WishedTagIdentity()
            .Of(wish),
        wish.PostId,
        wish.OwnerId,
        wish.Label
    )
);
