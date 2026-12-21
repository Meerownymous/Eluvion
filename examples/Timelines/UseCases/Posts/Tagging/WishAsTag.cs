using Eluvion.Craft;
using Timelines.UseCases.Tags;

namespace Timelines.UseCases.Posts.Tagging;

/// <summary>The tag the wish asks for, under the id its post and label give it.</summary>
public sealed class WishAsTag() : CraftEnvelope<PostTagging.Wish, Tag>(wish =>
    new Tag(
        new WishedTagIdentity()
            .Of(wish),
        wish.PostId,
        wish.OwnerId,
        wish.Label
    )
);
