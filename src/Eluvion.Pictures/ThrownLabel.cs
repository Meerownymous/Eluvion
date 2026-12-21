namespace Eluvion.Pictures;

/// <summary>An exception, written as the name of its class and its message: InvalidOperationException: broken.</summary>
public sealed class ThrownLabel : ILabel
{
    public IEnumerable<string> Written(object? value) =>
        new[] { value }
            .OfType<Exception>()
            .SelectMany(thrown =>
                new ClassLabel()
                    .Written(thrown)
                    .SelectMany(new BareLabel().Written)
                    .Select(name => $"{name}: {thrown.Message}")
            );
}
