using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The words for a yield on its way in, before any step acts.</summary>
public sealed class InboundYield() : TextEnvelope(() => INBOUND)
{
    private const string INBOUND = "Yield goes in, layer by layer. Nothing happens yet.";
}
