namespace Eluvion.Pictures;

/// <summary>Way to write a value in a picture.</summary>
public interface ILabel
{
    /// <summary>Text for the value, or none if this label can't write it.</summary>
    IEnumerable<string> Written(object value);
}
