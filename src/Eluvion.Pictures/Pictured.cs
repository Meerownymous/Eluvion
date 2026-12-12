using System.Collections;
using System.Text.Json;
using System.Text.Json.Nodes;
using Eluvion.Effect;
using Eluvion.Seed;
using Eluvion.Watch;

namespace Eluvion.Pictures;

/// <summary>
/// A seed yielding what the given use case yields, that writes the given title, the use case, what
/// its steps did and what came out as one JSON file into the given folder. With an empty folder it
/// writes nothing.
/// </summary>
public sealed class Pictured<T>(string title, ISeed<T> useCase, string folder) : SeedEnvelope<T>(
    () => folder.Length == 0 ? useCase.Yield() : Drawn(title, useCase, folder)
)
{
    /// <summary>The folder named in this environment variable takes the pictures.</summary>
    public const string FOLDER_VARIABLE = "ELUVION_PICTURES";

    /// <summary>A seed yielding what the given use case yields, pictured into the folder that ELUVION_PICTURES names.</summary>
    public Pictured(string title, ISeed<T> useCase)
        : this(
            title,
            useCase,
            Environment.GetEnvironmentVariable(FOLDER_VARIABLE) is { } named ? named : ""
        )
    { }

    private static async Task<T> Drawn(string title, ISeed<T> useCase, string folder)
    {
        var passages = new JsonArray();
        var picture = new JsonObject { ["title"] = title, ["useCase"] = useCase.GetType().FullName, ["passages"] = passages };
        try
        {
            var value = await new Watched<T>(
                useCase,
                new AsEffect<Passage>(passage =>
                    passages.Add(
                        Noting.Noted(passage)
                    )
                )
            )
                .Yield();
            picture["result"] = Noting.Label(value);
            return value;
        }
        catch (Exception cause)
        {
            picture["escaped"] = cause.GetType().Name;
            throw;
        }
        finally
        {
            Directory.CreateDirectory(folder);
            await File.WriteAllTextAsync(
                Path.Combine(folder, $"{Guid.NewGuid()}.json"),
                picture.ToJsonString(new JsonSerializerOptions { WriteIndented = true })
            );
        }
    }
}

/// <summary>
/// A picture of the run made while it stands, from its making until it is disposed, written under the given title as
/// one JSON file into the given folder as it is disposed: the title and what the steps of the run did. With an empty
/// folder it watches nothing and writes nothing.
/// </summary>
/// <example>
/// <code>
/// using (new Pictured("Keeps the moment of posting"))
///     post = await new TimelinePosting(wish, branch, now).Yield();
/// </code>
/// </example>
public sealed class Pictured : IDisposable
{
    private readonly string title;
    private readonly string folder;
    private readonly JsonArray passages = [];
    private readonly IDisposable watching;

    /// <summary>A picture of the run made while it stands, written into the folder that ELUVION_PICTURES names.</summary>
    public Pictured(string title)
        : this(
            title,
            Environment.GetEnvironmentVariable(Pictured<object>.FOLDER_VARIABLE) is { } named ? named : ""
        )
    { }

    /// <summary>A picture of the run made while it stands, written into the given folder.</summary>
    public Pictured(string title, string folder)
    {
        this.title = title;
        this.folder = folder;
        watching = folder.Length == 0
            ? new Unwatched()
            : Watching.Over(
                new AsEffect<Passage>(passage =>
                    passages.Add(
                        Noting.Noted(passage)
                    )
                )
            );
    }

    public void Dispose()
    {
        watching.Dispose();
        if (folder.Length == 0) return;
        Directory.CreateDirectory(folder);
        File.WriteAllText(
            Path.Combine(folder, $"{Guid.NewGuid()}.json"),
            new JsonObject { ["title"] = title, ["passages"] = passages.DeepClone() }
                .ToJsonString(new JsonSerializerOptions { WriteIndented = true })
        );
    }

    // where no folder takes the picture, nothing is watched
    private sealed class Unwatched : IDisposable
    {
        public void Dispose()
        { }
    }
}

/// <summary>A passage of a run, and a value on it, as a picture writes them.</summary>
internal static class Noting
{
    public static JsonObject Noted(Passage passage) => new()
    {
        ["step"] = passage.Step.GetType().Name
            .Split('`')[0],
        ["type"] = passage.Step.GetType().FullName?.Split('`')[0],
        ["deed"] = passage.Deed.ToString(),
        ["value"] = passage.Value is Exception thrown ? $"{thrown.GetType().Name}: {thrown.Message}" : Label(passage.Value)
    };

    // a collection is shown by how many it holds and of what, a union by the value it holds, everything else by its text
    public static string Label(object? value) => value switch
    {
        null => "",
        OneOf.IOneOf union => Label(union.Value),
        string text => Readable(text),
        IEnumerable items => Counted(items, value.GetType()),
        // a generic value that writes nothing of its own is written by its name and its types: AsBlob<Photo>
        _ when value.GetType() is { IsGenericType: true } type && $"{value}" == type.ToString() => Named(type),
        _ => Readable($"{value}")
    };

    private static string Named(Type type) =>
        type.IsGenericType
            ? $"{type.Name.Split('`')[0]}<{string.Join(", ", type.GetGenericArguments().Select(Named))}>"
            : type.Name;

    // a union writes its value behind the full name of its type, as OneOf does, and the value alone tells it;
    // an id is cut to its first four digits, which tell ids apart on a picture and leave it readable;
    // a list inside a record writes the full name of its own type, which says only what it holds: Changed[]
    private static string Readable(string text) =>
        System.Text.RegularExpressions.Regex.Replace(
            System.Text.RegularExpressions.Regex.Replace(
                System.Text.RegularExpressions.Regex.Replace(
                    System.Text.RegularExpressions.Regex.Replace(text, @"^(?:[A-Za-z_]\w*\.)+[A-Za-z_]\w*: ", ""),
                    @"[^\s,{}=\[\]]*`\d+\[([^\[\]]*)\]",
                    list =>
                        string.Join(
                            ", ",
                            list.Groups[1].Value.Split(',')
                                .Select(held =>
                                    held.Trim()
                                        .Split('.')[^1]
                                )
                        ) is var held && held.Contains(',')
                                ? $"({held})[]"
                                : $"{held}[]"
                ),
                @"\b(?:[A-Za-z_]\w*\.)+([A-Za-z_]\w*)\[\]",
                "$1[]"
            ),
            @"\b([0-9a-fA-F]{4})[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}\b",
            "$1…"
        );

    private static string Counted(IEnumerable items, Type collection)
    {
        var count = items.Cast<object>()
            .Count();
        var item = collection.GetInterfaces()
            .Append(collection)
            .Where(face => face.IsGenericType && face.GetGenericTypeDefinition() == typeof(IEnumerable<>))
            .Select(face => face.GetGenericArguments()[0].Name)
            .FirstOrDefault("value");
        // a name that ends in s already reads as many
        return count == 1 ? $"1 {item}" : item.EndsWith('s') ? $"{count} {item}" : $"{count} {item}s";
    }
}
