namespace Eluvion.Pictures.Tool;

/// <summary>What came out of the pictured run, or what escaped it; an empty text where the picture tells neither.</summary>
public sealed class EndText(Picture picture) : IText
{
    public string Text() =>
        new[] { picture.Result, picture.Escaped }
            .FirstOrDefault(end => end.Length > 0, "");
}
