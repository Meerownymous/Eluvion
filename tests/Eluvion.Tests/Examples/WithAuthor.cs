using Eluvion.Craft;
using Tonga.Enumerable;

namespace Eluvion.Tests.Examples;

/// <summary>Value together with its author, who is found in the catalog by id.</summary>
public sealed class WithAuthor<TInput>(string userId, IList<User> catalog) : CraftEnvelope<TInput, (TInput input, User author)>(input =>
    (
        input,
        catalog.FirstOne(user => user.UserId == userId, new ArgumentException($"UserId '{userId}' not found"))
            .Value()
    )
)
{ }
