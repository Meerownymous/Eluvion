namespace Eluvion.Pictures;

/// <summary>Label that writes a value with the given function.</summary>
public abstract class LabelEnvelope(Func<object, IEnumerable<string>> valueAsTexts) : ILabel
{
    public IEnumerable<string> Written(object value) => valueAsTexts(value);
}
