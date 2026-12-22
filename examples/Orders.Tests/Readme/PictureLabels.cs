using System.Xml.Linq;
using Eluvion.Pictures.Tool;
using Tonga.Enumerable;
using Tonga.Text;

namespace Orders.Tests.Readme;

/// <summary>The names on the labels of one kind among the given elements of pictures.</summary>
public sealed class PictureLabels(string kind, IEnumerable<XElement> elements) : EnumerableEnvelope<string>(
    elements.Where(element =>
        element.Attributes("class")
            .Any(kinds =>
                new Split(kinds.Value, " ")
                    .Contains(kind)
            )
    ).Select(label => label.Value)
        .AsDistinct()
)
{
    /// <summary>The names on the labels of the given kind in the pictures of the README.</summary>
    public PictureLabels(string kind) : this(
        kind,
        new XmlElements(
            new ResourceTexts("Images", typeof(PictureLabels))
        )
    )
    { }
}
