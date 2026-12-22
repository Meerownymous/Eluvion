using Eluvion.Craft;
using Tonga.Enumerable;

namespace Eluvion.Tests.Examples;

/// <summary>A value together with its author, found in the catalog by their id.</summary>
public sealed class WithAuthor<TInput>(string userId, IList<User> catalog) : CraftEnvelope<TInput, (TInput input, User author)>(input =>
    (
        input,
        catalog.FirstOne(
            user => user.UserId == userId,
            new ArgumentException($"UserId '{userId}' not found")
        ).Value()
    )
)
{ }
