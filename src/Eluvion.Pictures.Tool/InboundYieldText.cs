namespace Eluvion.Pictures.Tool;

/// <summary>The words for a yield on its way in, before any step acts: what every run says first.</summary>
public sealed class InboundYieldText : IText
{
    private const string INBOUND = "Yield goes in, layer by layer. Nothing happens yet.";

    public string Text() => INBOUND;
}
