using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>The chain of a post deletion whose Gone carries the given doc comment, beside a documented Gone of a photo.</summary>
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
