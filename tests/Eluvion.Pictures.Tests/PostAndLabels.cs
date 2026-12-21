namespace Eluvion.Pictures.Tests;

/// <summary>A post with its labels, under a name that ends in s.</summary>
public sealed record PostAndLabels(string Post, IReadOnlyList<string> Labels);
