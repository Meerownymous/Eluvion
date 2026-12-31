using Eluvion.Seed;

namespace Eluvion.Tests.Examples;

/// <summary>Seed that yields even if the token is cancelled, and notes its value in the given list.</summary>
public sealed class TokenIgnoringSeed<T>(IList<T> values, T value) : SeedEnvelope<T>(() => Task.FromResult(value)), ISeed<T>
{
    Task<T> ISeed<T>.Yield(CancellationToken cancel)
    {
        values.Add(value);
        return Task.FromResult(value);
    }
}
