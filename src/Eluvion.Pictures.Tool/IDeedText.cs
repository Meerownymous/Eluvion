namespace Eluvion.Pictures.Tool;

/// <summary>A text that tells what a step does.</summary>
public interface IDeedText
{
    /// <summary>What the step does as a verb phrase, or the given fallback where the text tells nothing.</summary>
    string Deed(string fallback);
}
