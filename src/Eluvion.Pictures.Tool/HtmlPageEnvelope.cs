namespace Eluvion.Pictures.Tool;

/// <summary>Page with the HTML that the given function makes.</summary>
public abstract class HtmlPageEnvelope(Func<string> html) : IHtmlPage
{
    public string Html() => html();
}
