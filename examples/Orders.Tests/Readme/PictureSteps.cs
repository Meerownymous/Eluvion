using System.Xml.Linq;
using Xunit;

namespace Orders.Tests.Readme;

/// <summary>
/// The names on the step labels of the pictures of the README.
/// </summary>
public sealed class PictureSteps() : TheoryData<string>(
    typeof(PictureSteps).Assembly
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
                        .Any(kind =>
                            kind.Value.Split(' ')
                                .Contains("step")
                        )
                )
        ).Select(label => label.Value)
        .Distinct()
);
