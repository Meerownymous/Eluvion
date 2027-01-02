using Eluvion.Craft;
using Eluvion.UseCase;

namespace Eluvion.Tests.Examples;

/// <summary>Use case without a wish that notes when its chain is built and when it runs.</summary>
public sealed class NotingTitle(ICollection<string> deeds) : UseCaseEnvelope<string>(start =>
{
    deeds.Add("built");
    return start.Craft(
        new AsCraft<ValueTuple, string>(_ =>
        {
            deeds.Add("ran");
            return "Green tea";
        })
    );
});
