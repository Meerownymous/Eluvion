using System.Text.Json.Nodes;
using Eluvion.Watch;

namespace Eluvion.Pictures;

/// <summary>A passage of a run as one object of a picture: the step, what it did, and the value it did it with.</summary>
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
            ).Written(passage.Value)
                .First()
        };
}
