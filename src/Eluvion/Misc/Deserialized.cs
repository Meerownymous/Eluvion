using System.Text.Json;
using Tonga;
using Tonga.Scalar;

namespace Eluvion.Misc;

/// <summary>Scalar with the given JSON text deserialized as <typeparamref name="TResult"/>.</summary>
public sealed class Deserialized<TResult>(TextMorph json) : ScalarEnvelope<TResult>(
    new NoNull<TResult>(() =>
        JsonSerializer.Deserialize<TResult>(json.Str(), new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true
        })
    )
) where TResult : notnull
{
    /// <summary>Scalar with the given text read as JSON and deserialized as <typeparamref name="TResult"/>.</summary>
    public Deserialized(IText text) : this(new TextMorph(text))
    { }
}
