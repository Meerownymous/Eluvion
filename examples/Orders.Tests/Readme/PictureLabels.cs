using System.Xml.Linq;
using Tonga.Enumerable;

namespace Orders.Tests.Readme;

/// <summary>
/// The names on the labels of the given kind in the pictures of the README.
/// </summary>
public sealed class PictureLabels(string kind)
    : EnumerableEnvelope<string>(() =>
        typeof(PictureLabels).Assembly
            .GetManifestResourceNames()
            .Where(name => name.EndsWith(".svg"))
            .SelectMany(name =>
                XDocument.Parse(
                    new EmbeddedText(name)
                        .Str()
                ).Descendants()
                    .Where(element =>
                        element.Name.LocalName == "text"
                        && element.Attributes("class")
                            .Any(kinds =>
                                kinds.Value.Split(' ')
                                    .Contains(kind)
                            )
                    )
            ).Select(label => label.Value)
            .Distinct()
    );
