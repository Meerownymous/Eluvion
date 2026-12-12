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
        : this(title, useCase, Environment.GetEnvironmentVariable(FOLDER_VARIABLE) is { } named ? named : "")
    { }

    private static async Task<T> Drawn(string title, ISeed<T> useCase, string folder)
    {
        var passages = new JsonArray();
        var picture = new JsonObject { ["title"] = title, ["useCase"] = useCase.GetType().FullName, ["passages"] = passages };
        try
        {
            var value = await new Watched<T>(useCase, new AsEffect<Passage>(passage => passages.Add(Noted(passage)))).Yield();
            picture["result"] = Label(value);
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

    private static JsonObject Noted(Passage passage) => new()
    {
        ["step"] = passage.Step.GetType().Name.Split('`')[0],
        ["deed"] = passage.Deed.ToString(),
        ["value"] = passage.Value is Exception thrown ? $"{thrown.GetType().Name}: {thrown.Message}" : Label(passage.Value)
    };

    // a collection is shown by how many it holds and of what, a union by the value it holds, everything else by its text
    private static string Label(object? value) => value switch
    {
        null => "",
        OneOf.IOneOf union => Label(union.Value),
        string text => Readable(text),
        IEnumerable items => Counted(items, value.GetType()),
        _ => Readable($"{value}")
    };

    // a union writes its value behind the full name of its type, as OneOf does, and the value alone tells it;
    // an id is cut to its first four digits, which tell ids apart on a picture and leave it readable;
    // a list inside a record writes the full name of its own type, which says only what it holds: Changed[]
    private static string Readable(string text) =>
        System.Text.RegularExpressions.Regex.Replace(
            System.Text.RegularExpressions.Regex.Replace(
                System.Text.RegularExpressions.Regex.Replace(
                    System.Text.RegularExpressions.Regex.Replace(text, @"^(?:[A-Za-z_]\w*\.)+[A-Za-z_]\w*: ", ""),
                    @"[^\s,{}=\[\]]*`\d+\[([^\[\]]*)\]",
                    list => string.Join(", ", list.Groups[1].Value.Split(',').Select(held => held.Trim().Split('.')[^1])) is var held && held.Contains(',') ? $"({held})[]" : $"{held}[]"
                ),
                @"\b(?:[A-Za-z_]\w*\.)+([A-Za-z_]\w*)\[\]",
                "$1[]"
            ),
            @"\b([0-9a-fA-F]{4})[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}\b",
            "$1…"
        );

    private static string Counted(IEnumerable items, Type collection)
    {
        var count = items.Cast<object>().Count();
        var item = collection.GetInterfaces()
            .Append(collection)
            .Where(face => face.IsGenericType && face.GetGenericTypeDefinition() == typeof(IEnumerable<>))
            .Select(face => face.GetGenericArguments()[0].Name)
            .FirstOrDefault("value");
        // a name that ends in s already reads as many
        return count == 1 ? $"1 {item}" : item.EndsWith('s') ? $"{count} {item}" : $"{count} {item}s";
    }
}
