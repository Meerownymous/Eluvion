using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>Result of the pictured run or the exception that escaped it, or an empty text if the picture shows neither.</summary>
public sealed class RunEnd(Picture picture) : TextEnvelope(() =>
    new[] { picture.Result, picture.Escaped }
        .FirstOrDefault(end => end.Length > 0, "")
);
