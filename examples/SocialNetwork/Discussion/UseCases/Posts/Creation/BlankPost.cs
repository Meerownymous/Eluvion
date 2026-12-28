using Apia.Memory.Branch.Commit;
using Eluvion.Craft;
using OneOf;
using SocialNetwork.UseCases;
using Tonga;

namespace SocialNetwork.Discussion.UseCases.Posts.Creation;

/// <summary>Unacceptable, where the post has no text.</summary>
public sealed class BlankPost()
    : CraftEnvelope<Post, IOptional<OneOf<Post, Unacceptable, Stale>>>(
        new ConditionalCraft<Post, OneOf<Post, Unacceptable, Stale>>(
            post => string.IsNullOrWhiteSpace(post.Text),
            _ => new Unacceptable("A post needs a text.")
        )
    );
