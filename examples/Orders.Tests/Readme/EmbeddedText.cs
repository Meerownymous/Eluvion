using Eluvion.Misc;
using Tonga.Text;

namespace Orders.Tests.Readme;

/// <summary>
/// The text of the resource of the given name in the test assembly.
/// </summary>
public sealed class EmbeddedText(string name) : TextEnvelope(() =>
    new StreamReader(
        new ArrivedScalar<Stream>(() =>
            typeof(EmbeddedText).Assembly
                .GetManifestResourceStream(name)
        ).Value()
    ).ReadToEnd()
);
