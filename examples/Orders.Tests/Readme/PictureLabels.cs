using System.Xml.Linq;
using Eluvion.Pictures.Tool;
using Tonga.Enumerable;
using Tonga.Text;

namespace Orders.Tests.Readme;

/// <summary>Names on all labels of one kind in the given picture elements.</summary>
public sealed class PictureLabels(string kind, IEnumerable<XElement> elements) : EnumerableEnvelope<string>(
    elements.AsFiltered(element =>
        element.Attributes("class")
            .Any(kinds =>
                new Split(kinds.Value, " ")
                    .Contains(kind)
            )
    ).AsMapped(label => label.Value)
        .AsDistinct()
)
{
    /// <summary>Names on all labels of one kind in the README's pictures.</summary>
    public PictureLabels(string kind) : this(
        kind,
        new XmlElements(
            new ResourceTexts("Images")
        )
    )
    { }
}
