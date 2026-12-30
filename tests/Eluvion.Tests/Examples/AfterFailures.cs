using Eluvion.Craft;

namespace Eluvion.Tests.Examples;

/// <summary>Craft that fails the given number of times before it passes its number on, and notes each number it takes.</summary>
public sealed class AfterFailures(int failures, IList<int> taken, Exception cause) : CraftEnvelope<int, int>(number =>
{
    taken.Add(number);
    if (taken.Count <= failures) throw cause;
    return number;
})
{
    /// <summary>Craft that notes the numbers it takes and fails with the message "down".</summary>
    public AfterFailures(int failures, IList<int> taken) : this(failures, taken, new SectionBroke("down"))
    { }

    /// <summary>Craft that fails with the given exception.</summary>
    public AfterFailures(int failures, Exception cause) : this(failures, new List<int>(), cause)
    { }

    /// <summary>Craft that fails with the message "down".</summary>
    public AfterFailures(int failures) : this(failures, new List<int>())
    { }
}
