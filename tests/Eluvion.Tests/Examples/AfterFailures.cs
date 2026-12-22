using Eluvion.Craft;

namespace Eluvion.Tests.Examples;

/// <summary>A craft that hands its number on once it has failed the given count of times, and notes each number it takes.</summary>
public sealed class AfterFailures(int failures, IList<int> taken, Exception cause) : CraftEnvelope<int, int>(number =>
{
    taken.Add(number);
    if (taken.Count <= failures) throw cause;
    return number;
})
{
    /// <summary>A craft that notes the numbers it takes and fails with the message "down".</summary>
    public AfterFailures(int failures, IList<int> taken) : this(failures, taken, new SectionBroke("down"))
    { }

    /// <summary>A craft that fails with the given cause.</summary>
    public AfterFailures(int failures, Exception cause) : this(failures, new List<int>(), cause)
    { }

    /// <summary>A craft that fails with the message "down".</summary>
    public AfterFailures(int failures) : this(failures, new List<int>())
    { }
}
