using System.Xml.Linq;
using Tonga.Enumerable;

namespace Orders.Tests.Readme;

/// <summary>Every element of the given XML texts, at any depth.</summary>
public sealed class XmlElements(IEnumerable<string> texts) : EnumerableEnvelope<XElement>(
    texts.SelectMany(text =>
        XDocument.Parse(text)
            .Descendants()
    )
);
