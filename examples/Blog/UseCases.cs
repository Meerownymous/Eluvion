using Eluvion;
using Eluvion.Effect;
using Eluvion.Flow;
using Eluvion.Reversible;
using Eluvion.Seed;

namespace Blog;

/// <summary>A post written from the given body by the given user, stored, indexed and announced.</summary>
public sealed class PostCreation(string body, string userId, Store<User> users, Store<Post> posts, Store<Post> index, Log bus)
    : SeedEnvelope<Post>(
        new SeedFromJson<CreatePostCommand>(body)
            .Effect(
                new Validated<CreatePostCommand>(new TitleGiven(), new TitleWithinLimit())
            )
            .Craft(
                new WithAuthor(userId, users)
            )
            .Craft(new AsPost())
            .Effect(
                new InRepo<Post>(posts)
            )
            .Effect(
                new InSearchIndex(index)
            )
            .Trigger(
                new Published<PostCreated>(bus)
            )
    );

/// <summary>The recent posts of the given user that the user wrote, removed from the given posts.</summary>
public sealed class PostsDeletion(UserId userId, User user, Store<Post> posts) : SeedEnvelope<IEnumerable<Post>>(
    userId.AsSeed()
        .Craft(
            new RecentPosts(posts)
        )
        .Spread()
        .Matching(
            new DeletableBy(user)
        )
        .Effect(
            new Deleted(posts)
        )
        .Drained()
);

/// <summary>The recent posts of the given user, indexed, and stored where there is at least one.</summary>
public sealed class PostsIndexing(UserId userId, Store<Post> posts, Store<Post> index, Store<Post> archive, Log log)
    : SeedEnvelope<IEnumerable<Post>>(
        userId.AsSeed()
            .Craft(
                new RecentPosts(posts)
            )
            .Spread()
            .Effect(
                new InSearchIndex(index)
            )
            .Drained()
            .AtLeast(
                1,
                onMet: new Stored(archive),
                onShort: new NothingFound(log)
            )
    );

/// <summary>The order under the given id, its goods reserved, charged and approved, taken back where storing it fails.</summary>
public sealed class OrderApproval(OrderId orderId, Store<Order> orders, Log ledger, Log psp, Log log, Log bus, string approver)
    : SeedEnvelope<Order>(
        orderId.AsSeed()
            .Craft(
                new OrderFromRepo(orders)
            )
            .Reversible(
                new ReversalFailureLogged(log)
            )
            .Effect(
                new ReservedStock(ledger),
                new ReleasedStock(ledger)
            )
            .Effect(
                new ChargedPayment(psp),
                new RefundedPayment(psp)
            )
            .Craft(
                new AsApproved(approver)
            )
            .Effect(
                new InOrderRepo(orders),
                new WithdrawnOrder(orders)
            )
            .Settled()
            .Trigger(
                new Published<OrderApproved>(bus)
            )
    );
