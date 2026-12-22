namespace Eluvion.Pictures.Tool;

/// <summary>The docs of classes, by name.</summary>
public interface IClassDocs
{
    /// <summary>The doc of the class with the given name; none where it has none.</summary>
    IEnumerable<Doc> Of(string name);

    /// <summary>The words of the doc of the class with the given name; an empty text where it has none.</summary>
    string Text(string name);
}
