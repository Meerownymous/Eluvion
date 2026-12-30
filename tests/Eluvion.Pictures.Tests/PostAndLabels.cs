namespace Eluvion.Pictures.Tests;

/// <summary>Post with its labels, as a class with a name that ends in s.</summary>
public sealed record PostAndLabels(string Post, IReadOnlyList<string> Labels);
