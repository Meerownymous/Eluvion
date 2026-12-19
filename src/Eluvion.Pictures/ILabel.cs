namespace Eluvion.Pictures;

/// <summary>A way a picture writes a value.</summary>
/// <remarks>
/// A label is asked rather than chosen: it answers with the words for a value it writes and with none for a value it
/// does not, so the labels of a picture stand side by side and the first that answers writes the value.
/// </remarks>
public interface ILabel
{
    /// <summary>The words for the given value: one text where this label writes it, none where it does not.</summary>
    IEnumerable<string> Written(object? value);
}
