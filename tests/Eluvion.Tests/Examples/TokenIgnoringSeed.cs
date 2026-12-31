using Eluvion.Seed;

namespace Eluvion.Tests.Examples;

/// <summary>The given seed, which yields even if the token is cancelled.</summary>
public sealed class TokenIgnoringSeed<T>(ISeed<T> seed) : SeedEnvelope<T>(seed), ISeed<T>
{
    Task<T> ISeed<T>.Yield(CancellationToken cancel) => Yield();
}
