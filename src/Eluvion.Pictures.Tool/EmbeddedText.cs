using Eluvion.Misc;

namespace Eluvion.Pictures.Tool;

/// <summary>The text of the resource of the given name that travels inside the tool.</summary>
public sealed class EmbeddedText(string name)
{
    /// <summary>The text, read to its end.</summary>
    public string Text() =>
        new StreamReader(
            new ArrivedScalar<Stream>(() =>
                typeof(EmbeddedText).Assembly.GetManifestResourceStream(name)
            )
                .Value()
        )
            .ReadToEnd();
}
