using Eluvion.Craft;
using Eluvion.Seed;
using Eluvion.UseCase;

namespace Eluvion.Tests.Examples;

/// <summary>Use case without a wish that always refuses in its section.</summary>
public sealed class VerifiedTitle() : UseCaseEnvelope<string>(start =>
    start
        .VerifiedAgainst(new ConditionalCraft<ValueTuple, string>((_, _) => Task.FromResult(true), _ => "no title"))
        .Craft(new AsCraft<ValueTuple, string>(_ => "Green tea"))
);
