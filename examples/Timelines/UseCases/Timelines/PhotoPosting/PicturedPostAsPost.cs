using Eluvion.Craft;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>The post alone, its photo ids left behind.</summary>
public sealed class PicturedPostAsPost() : CraftEnvelope<PicturedPost, Post>(pictured =>
    pictured.Post
);
