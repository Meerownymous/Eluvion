using Eluvion.Flow;
using Eluvion.Tests.Flow;

namespace Eluvion.Tests.Examples;

/// <summary>Flow that spawns even if the token is cancelled, and runs the given action before each value.</summary>
public sealed class TokenIgnoringFlow<T>(IEnumerable<T> values, Action act) : FlowEnvelope<T>(_ =>
    new AsAsyncEnumerable<T>(
        values.Select(value =>
        {
            act();
            return value;
        })
    )
)
{ }
