using Eluvion.Craft;
using Eluvion.UseCase;

namespace Eluvion.Pictures.Tests;

/// <summary>Use case without a wish that always gives the same number.</summary>
public sealed class GivenAnswer(int number) : UseCaseEnvelope<int>(start =>
    start.Craft(new AsCraft<ValueTuple, int>(_ => number))
);
