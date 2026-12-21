using Eluvion;
using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Fact;
using Eluvion.Reversible;
using Eluvion.Trigger;

namespace Blog;

// The world of the README, small.
/// <summary>The id of a user.</summary>
public sealed record UserId(string Id);
/// <summary>A user.</summary>
public sealed record User(string Id);
/// <summary>The wish to create a post.</summary>
public sealed record CreatePostCommand(string Title, string Text);
/// <summary>A command with its author.</summary>
public sealed record AuthoredCommand(CreatePostCommand Command, User Author);
/// <summary>A post.</summary>
public sealed record Post(int No, string Title, string Author);
/// <summary>The event that a post was created.</summary>
public sealed record PostCreated(Post Post);
/// <summary>The id of an order.</summary>
public sealed record OrderId(int Id);
/// <summary>An order.</summary>
public sealed record Order(int Id, bool Approved);
/// <summary>The event that an order was approved.</summary>
public sealed record OrderApproved(int Id);
/// <summary>A list of items, broken where it is told so.</summary>
public sealed record Store<T>
{
    /// <summary>The items.</summary>
    public List<T> Items { get; } = new();
    /// <summary>Whether a write fails.</summary>
    public bool Broken { get; init; }
}
/// <summary>Lines written one after another.</summary>
public sealed record Log
{
    /// <summary>The lines.</summary>
    public List<string> Lines { get; } = new();
}

/// <summary>The given command together with the user that its id names among the users.</summary>
public sealed class WithAuthor(string userId, Store<User> users) : CraftEnvelope<CreatePostCommand, AuthoredCommand>(
    cmd =>
        new AuthoredCommand(
            cmd,
            users.Items.First(u => u.Id == userId)
        )
);
/// <summary>A post written from an authored command.</summary>
public sealed class AsPost() : CraftEnvelope<AuthoredCommand, Post>(a => new Post(0, a.Command.Title, a.Author.Id));
/// <summary>An effect that adds the value it is given to the given repo.</summary>
public sealed class InRepo<T>(Store<T> repo) : EffectEnvelope<T>(x => repo.Items.Add(x));
/// <summary>An effect that adds the post it is given to the index.</summary>
public sealed class InSearchIndex(Store<Post> index) : EffectEnvelope<Post>(p => index.Items.Add(p));
/// <summary>A trigger that announces the event on the given bus.</summary>
public sealed class Published<T>(Log bus, string what = "") : TriggerEnvelope(() => bus.Lines.Add(typeof(T).Name + what));
/// <summary>The posts the given repo holds, for the user it is given.</summary>
public sealed class RecentPosts(Store<Post> posts) : CraftEnvelope<UserId, IEnumerable<Post>>(_ => posts.Items.ToList());
/// <summary>The fact that a post was written by the given user.</summary>
public sealed class DeletableBy(User user) : FactEnvelope<Post>(p => p.Author == user.Id, "DeletableBy");
/// <summary>An effect that removes the post it is given from the given repo.</summary>
public sealed class Deleted(Store<Post> repo) : EffectEnvelope<Post>(p => repo.Items.Remove(p));
/// <summary>An effect that adds the posts it is given to the given repo.</summary>
public sealed class Stored(Store<Post> repo) : EffectEnvelope<IEnumerable<Post>>(ps => repo.Items.AddRange(ps));
/// <summary>An effect that writes to the given log that nothing was found.</summary>
public sealed class NothingFound(Log log) : EffectEnvelope<IEnumerable<Post>>(_ => log.Lines.Add("nothing"));
/// <summary>The order the given orders hold under the id it is given.</summary>
public sealed class OrderFromRepo(Store<Order> orders) : CraftEnvelope<OrderId, Order>(id => orders.Items.First(o => o.Id == id.Id));
/// <summary>An effect that reserves the goods of the order it is given in the given ledger.</summary>
public sealed class ReservedStock(Log ledger) : EffectEnvelope<Order>(o => ledger.Lines.Add("reserved"));
/// <summary>An effect that releases the goods of the order it is given in the given ledger.</summary>
public sealed class ReleasedStock(Log ledger) : EffectEnvelope<Order>(o => ledger.Lines.Add("released"));
/// <summary>An effect that charges the order it is given through the given payment provider.</summary>
public sealed class ChargedPayment(Log psp) : EffectEnvelope<Order>(o => psp.Lines.Add("charged"));
/// <summary>An effect that refunds the order it is given through the given payment provider.</summary>
public sealed class RefundedPayment(Log psp) : EffectEnvelope<Order>(o => psp.Lines.Add("refunded"));
/// <summary>The order it is given, approved by the given approver.</summary>
public sealed class AsApproved(string approver) : CraftEnvelope<Order, Order>(o => o with { Approved = true });
/// <summary>An effect that adds the order it is given to the given orders, and throws while they are broken.</summary>
public sealed class InOrderRepo(Store<Order> orders) : EffectEnvelope<Order>(o =>
{
    if (orders.Broken) throw new IOException("the order store is down");
    orders.Items.Add(o);
});
/// <summary>An effect that removes the order it is given from the given orders.</summary>
public sealed class WithdrawnOrder(Store<Order> orders) : EffectEnvelope<Order>(o => orders.Items.Remove(o));
/// <summary>An effect that writes a failed reversal to the given log.</summary>
public sealed class ReversalFailureLogged(Log log) : EffectEnvelope<ReversalFailure<Order>>(f => log.Lines.Add(f.Cause.Message));
/// <summary>The fact that a command carries a title.</summary>
public sealed class TitleGiven() : FactEnvelope<CreatePostCommand>(command => command.Title != "", "TitleGiven");
/// <summary>The fact that the title of a command is shorter than 80 characters.</summary>
public sealed class TitleWithinLimit() : FactEnvelope<CreatePostCommand>(command => command.Title.Length < 80, "TitleWithinLimit");
