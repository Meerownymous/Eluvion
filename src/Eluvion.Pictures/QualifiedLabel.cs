namespace Eluvion.Pictures;

/// <summary>A class as .NET writes it, written by its name and namespace without what it is of: <c>Eluvion.Craft.AsCraft</c>.</summary>
public sealed class QualifiedLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        new[] { value }
            .OfType<string>()
            .Select(text => text.Split('`')[0]);
}
