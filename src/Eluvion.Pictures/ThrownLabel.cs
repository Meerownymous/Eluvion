namespace Eluvion.Pictures;

/// <summary>An exception, written as the name of its class and its message: InvalidOperationException: broken.</summary>
public sealed class ThrownLabel : ILabel
{
    public IEnumerable<string> Written(object value) =>
#pragma warning disable STRICT1022
        value is Exception thrown
#pragma warning restore STRICT1022
            ? new BareLabel()
                .Written(thrown)
                .Select(name => $"{name}: {thrown.Message}")
            : [];
}
