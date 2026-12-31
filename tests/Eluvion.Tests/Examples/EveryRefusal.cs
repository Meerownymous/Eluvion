using Eluvion.Refusal;
using Tonga.Enumerable;

namespace Eluvion.Tests.Examples;

/// <summary>Each kind of refusal twice, once with a text and once with a number.</summary>
public sealed class EveryRefusal(string text, int number) : EnumerableEnvelope<IRefusal>(
    [
        new NoSuch(text),
        new NoSuch<int>(number),
        new Unacceptable(text),
        new Unacceptable<int>(number),
        new Forbidden(text),
        new Forbidden<int>(number),
        new Conflict(text),
        new Conflict<int>(number)
    ]
);
