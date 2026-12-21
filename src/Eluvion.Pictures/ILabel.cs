namespace Eluvion.Pictures;

/// <summary>A way a picture writes a value.</summary>
/// <remarks>The labels of a picture stand side by side, and the first one that answers writes the value.</remarks>
public interface ILabel
{
    /// <summary>The words for the given value: one text where this label writes it, none where it does not.</summary>
    IEnumerable<string> Written(object? value);
}
