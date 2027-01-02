using Eluvion.Craft;
using OneOf;
using Replycate;

namespace Eluvion.Tests.Examples;

/// <summary>Craft that notes each number and yields how many it has noted, after the given number of conflicts.</summary>
public sealed class CountAfterConflicts(IList<int> noted, int conflicts) : CraftEnvelope<int, OneOf<int, Conflict>>(number =>
{
    noted.Add(number);
    return noted.Count > conflicts
        ? noted.Count
        : new Conflict($"{noted.Count}");
});
