using System.Text.Json.Nodes;
using Eluvion.Watch;

namespace Eluvion.Pictures;

/// <summary>
/// The given passage of a run as a picture writes it: the step by the name of its class and by its full name, what it
/// did, and the value it did it with, an exception by the name of its class and its message.
/// </summary>
public sealed class NotedPassage(Passage passage)
{
    /// <summary>The passage as one object of the picture.</summary>
    public JsonObject Json() =>
        new()
        {
            ["step"] = new ClassName(passage.Step)
                .Short(),
            ["type"] = new ClassName(passage.Step)
                .Full(),
            ["deed"] = passage.Deed.ToString(),
            ["value"] = new FirstLabel(
                new ThrownLabel(),
                new ValueLabel()
            )
                .Written(passage.Value)
                .First()
        };
}
