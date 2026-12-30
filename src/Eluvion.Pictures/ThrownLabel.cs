namespace Eluvion.Pictures;

/// <summary>Label for an exception with the name of its class and its message: InvalidOperationException: broken.</summary>
public sealed class ThrownLabel : ILabel
{
    public IEnumerable<string> Written(object value) =>
#pragma warning disable SNIP1022_ClassQuestion
        value is Exception thrown
#pragma warning restore SNIP1022_ClassQuestion
            ? new BareLabel()
                .Written(thrown)
                .Select(name => $"{name}: {thrown.Message}")
            : [];
}
