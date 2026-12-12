using System.Text.RegularExpressions;

namespace Eluvion.Pictures;

/// <summary>
/// The name of the class of the given object, as the object writes it: an object that writes nothing of its own
/// writes the full name of its class, and an exception writes it ahead of its message. A step and a use case write
/// nothing of their own, so a picture names them by what they write.
/// </summary>
public sealed class ClassName(object written)
{
    /// <summary>The class as its object writes it, its type arguments included: Eluvion.Craft.AsCraft`2[System.Int32,System.Int32].</summary>
    public string Text() =>
        Regex.Match($"{written}", @"^[^\s:]+")
            .Value;

    /// <summary>The full name of the class, its type parameters left off: Eluvion.Craft.AsCraft.</summary>
    public string Full() =>
        Text()
            .Split('`')[0];

    /// <summary>The name of the class alone: AsCraft.</summary>
    public string Short() =>
        new TypeText(
            Text()
        )
            .Bare();
}
