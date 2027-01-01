using Eluvion.Refusal;
using Xunit;

namespace Eluvion.Tests.Examples;

/// <summary>Every refusal as C# fills an array with it, without a content.</summary>
public sealed class UnmadeRefusals() : TheoryData<IRefusal>(
    default(NoSuch),
    default(NoSuch<string>),
    default(Unacceptable),
    default(Unacceptable<string>),
    default(Forbidden),
    default(Forbidden<string>),
    default(Conflict),
    default(Conflict<string>)
);
