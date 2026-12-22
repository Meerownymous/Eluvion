using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Eluvion.Pictures.Tool;

/// <summary>A dictionary of the given keys, which reads the value of a key when it is asked for it.</summary>
public abstract class ReadOnlyDictionaryEnvelope<TKey, TValue>(
    Func<IEnumerable<TKey>> keys,
    Func<TKey, IEnumerable<TValue>> keyAsFound
) : IReadOnlyDictionary<TKey, TValue>
{
    public TValue this[TKey key] =>
        TryGetValue(key, out var value) ? value : throw new KeyNotFoundException($"{key}");

    public IEnumerable<TKey> Keys => keys();

    public IEnumerable<TValue> Values =>
        keys()
            .Select(key => this[key]);

    public int Count =>
        keys()
            .Count();

    public bool ContainsKey(TKey key) =>
        keyAsFound(key)
            .Any();

    public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
    {
        var found = keyAsFound(key)
            .Take(1)
            .ToList();
        value = found.FirstOrDefault();
        return found.Count > 0;
    }

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() =>
        keys()
            .Select(key => new KeyValuePair<TKey, TValue>(key, this[key]))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
