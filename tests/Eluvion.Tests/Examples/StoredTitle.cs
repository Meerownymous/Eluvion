using Eluvion.Craft;
using Eluvion.UseCase;

namespace Eluvion.Tests.Examples;

/// <summary>Use case without a wish that answers with the title the function finds.</summary>
public sealed class StoredTitle(Func<CancellationToken, Task<string>> cancelAsTitle) : UseCaseEnvelope<string>(start =>
    start.Craft(new AsCraft<ValueTuple, string>((_, cancel) => cancelAsTitle(cancel)))
);
