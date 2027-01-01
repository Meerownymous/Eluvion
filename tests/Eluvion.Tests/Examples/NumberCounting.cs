using Eluvion.Seed;
using Eluvion.UseCase;
using Tonga;

namespace Eluvion.Tests.Examples;

/// <summary>Use case that notes each number it is asked for and answers how many it has noted.</summary>
public sealed class NumberCounting(IList<int> noted) : UseCaseEnvelope<int, int>(seed =>
    seed
        .Effect(new InList<int>(noted))
        .Craft(_ => noted.Count)
);
