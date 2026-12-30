using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis;
using Tonga;

namespace Eluvion.Pictures.Tests;

/// <summary>CraftSwitch in which a posting runs its refusals after the given calls, compiled against Eluvion and written with the classes in its angle brackets.</summary>
public sealed class CraftSwitchBehind(string ahead, string refusals, IScalar<Compilation> eluvion) : SeedEnvelope<IEnumerable<string>>(
    new WrittenSwitch(
        "Posting",
        new ParsedSources(
            [
                $$"""
                using Eluvion;
                using Eluvion.Craft;
                using Eluvion.Effect;
                using Eluvion.Flow;
                using Eluvion.Reversible;
                using Eluvion.Seed;
                using Eluvion.Trigger;
                using Eluvion.UseCase;
                using OneOf;
                using System.Collections.Generic;
                using Tonga;

                public sealed record Post(string Title, string? Nickname = null);
                public sealed record Like(string Title);
                public sealed record Stale();
                public sealed class WishAsPost() : CraftEnvelope<Posting.Wish, Post>(wish => new Post(wish.Title));
                public sealed class WishAsPosts() : CraftEnvelope<Posting.Wish, IEnumerable<Post>>(wish => new[] { new Post(wish.Title) });
                public sealed class WishAsOutcome() : CraftEnvelope<Posting.Wish, OneOf<Post, Stale>>(_ => new Stale());
                public sealed class WishAsPackage() : CraftEnvelope<Posting.Wish, Package>(_ => new Package());
                public sealed class WishAsPackages() : CraftEnvelope<Posting.Wish, IEnumerable<Package>>(_ => new[] { new Package() });
                public sealed class PostAsLike() : CraftEnvelope<Post, Like>(post => new Like(post.Title));
                public sealed class PostAsPosts() : CraftEnvelope<Post, IEnumerable<Post>>(post => new[] { post });
                public sealed class LikeAsPost() : CraftEnvelope<Like, Post>(like => new Post(like.Title));
                public sealed class FoundAsOutcome() : CraftEnvelope<IOptional<Post>, OneOf<Post, Stale>>(_ => new Stale());
                public sealed class LikedPost() : CraftEnvelope<Post, IOptional<Like>>(new ConditionalCraft<Post, Like>(_ => true, post => new Like(post.Title)));
                public sealed class InRepo() : EffectEnvelope<Post>(_ => { });
                public sealed class InArchive() : EffectEnvelope<IEnumerable<Post>>(_ => { });
                public sealed class InBucket() : EffectEnvelope<ReversalFailure<Post>>(_ => { });
                public sealed class Noticed() : TriggerEnvelope(() => { });
                public sealed class Refused() : SeedEnvelope<IOptional<Stale>>(new ConditionalSeed<Stale>(() => true, new Stale()));
                public sealed class Unwanted<TOut>(TOut outcome) : CraftEnvelope<Post, IOptional<TOut>>(new ConditionalCraft<Post, TOut>(_ => true, _ => outcome));
                public sealed class Removed() : Eluvion.Craft.CraftEnvelope<Post, IOptional<Stale>>(new ConditionalCraft<Post, Stale>(_ => true, _ => new Stale()));
                public sealed class Withdrawn() : CraftEnvelope<Post, IOptional<Stale>>(new ConditionalCraft<Post, Stale>(_ => true, _ => new Stale()));
                public static class PostSmarts
                {
                    public static ISeed<Like> Liked(this ISeed<Post> origin) => origin.Craft(new PostAsLike());
                    public static ISeed<Stale> SettledAsStale<T>(this ISection<T, Stale> section) => section.Settled(new AsCraft<T, Stale>(_ => new Stale()));
                }
                public sealed class Posting(ICraft<Post, Like> craft, IEffect<Post> effect, ITrigger trigger, ICraft<Post, IOptional<Stale>> refusal)
                    : UseCaseEnvelope<Posting.Wish, Stale>(seed => seed{{ahead}}.VerifiedAgainst({{refusals}}).SettledAsStale())
                {
                    public sealed record Wish(string Title);
                }
                """
            ]
        ),
        eluvion
    )
)
{
    /// <summary>CraftSwitch in which a posting runs one refusal after the given calls, compiled against Eluvion and written with the classes in its angle brackets.</summary>
    public CraftSwitchBehind(string ahead, IScalar<Compilation> eluvion) : this(ahead, "new Refused()", eluvion)
    { }
}
