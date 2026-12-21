using System.Text.Json;
using System.Text.Json.Nodes;
using Eluvion.Effect;
using Eluvion.Seed;
using Eluvion.Watch;

namespace Eluvion.Pictures;

/// <summary>A seed that yields what the given use case yields and writes a picture of the run into a folder, where one is named.</summary>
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
        var picture = new JsonObject
        {
            ["title"] = title,
            ["useCase"] = new ClassName(useCase)
                .Text(),
            ["passages"] = passages
        };
        try
        {
            var value = await new Watched<T>(
                useCase,
                new AsEffect<Passage>(passage =>
                    passages.Add(
                        new NotedPassage(passage)
                            .Json()
                    )
                )
            ).Yield();
            picture["result"] = new ValueLabel()
                .Written(value)
                .First();
            return value;
        }
        catch (Exception cause)
        {
            picture["escaped"] = new ClassName(cause)
                .Short();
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

/// <summary>A picture of the steps that run from its making until it is disposed, written into a folder, where one is named.</summary>
/// <example>
/// <code>
/// using (new Pictured("Keeps the moment of posting"))
///     post = await new TimelinePosting(wish, branch, now).Yield();
/// </code>
/// </example>
// A using ends the pictured stretch, so it is an IDisposable alone, as Stretch in Watching is (DESIGN_GUIDE, The rules of Strictify).
#pragma warning disable STRICT1003
public sealed class Pictured : IDisposable
#pragma warning restore STRICT1003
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
                        new NotedPassage(passage)
                            .Json()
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
    // A using ends the pictured stretch, so it is an IDisposable alone, as Stretch in Watching is (DESIGN_GUIDE, The rules of Strictify).
#pragma warning disable STRICT1003
    private sealed class Unwatched : IDisposable
#pragma warning restore STRICT1003
    {
        public void Dispose()
        { }
    }
}
