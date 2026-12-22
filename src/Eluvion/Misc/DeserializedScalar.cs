using System.Text.Json;
using Tonga;
using Tonga.Scalar;

namespace Eluvion.Misc;

/// <summary>A scalar whose value is the given JSON text deserialized as <typeparamref name="TResult"/>.</summary>
public sealed class DeserializedScalar<TResult>(TextMorph json) : ScalarEnvelope<TResult>(
    new ArrivedScalar<TResult>(() =>
        JsonSerializer.Deserialize<TResult>(json.Str(), new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true
        })
    )
) where TResult : notnull
{
    /// <summary>A scalar whose value is the given text interpreted as JSON and deserialized as <typeparamref name="TResult"/>.</summary>
    public DeserializedScalar(IText text) : this(
        new TextMorph(text)
    )
    { }
}
