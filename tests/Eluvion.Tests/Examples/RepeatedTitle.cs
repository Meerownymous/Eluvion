using Eluvion.Craft;
using Eluvion.Fact;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Replycate;

namespace Eluvion.Tests.Examples;

/// <summary>Use case without a wish that conflicts on its first run and gives a title on the second.</summary>
public sealed class RepeatedTitle(Func<int> run) : UseCaseEnvelope<OneOf<string, Conflict>>(start =>
    start
        .Craft(
            new AsCraft<ValueTuple, OneOf<string, Conflict>>(_ =>
            {
                var number = run();
                return number < 2 ? new Conflict("The title changed.") : $"title {number}";
            })
        ).RetriedOn(new Any<Conflict>(), attempts: 2)
);
