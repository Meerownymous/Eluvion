using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>Chain of a post deletion with the given doc comment on its Gone, next to another documented Gone for photos.</summary>
public sealed class PostDeletionChain(string doc) : SeedEnvelope<Chain>(
    new ReadChain(
        "PostDeletion",
        $$"""
        namespace App.Photos
        {
            /// <summary>The photo gone.</summary>
            public sealed class Gone(Store repo) : EffectEnvelope<Photo>(_ => { });
        }
        namespace App.Posts
        {
            {{doc}}
            public sealed class Gone(Store repo) : EffectEnvelope<Post>(_ => { });
            public sealed class PostDeletion(Post post, Store repo) : UseCaseEnvelope<Post>(post.AsSeed().Effect(new Gone(repo)));
        }
        """
    )
);
