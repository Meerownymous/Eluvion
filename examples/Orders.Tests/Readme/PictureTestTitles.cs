using Xunit;

namespace Orders.Tests.Readme;

/// <summary>Titles on the test labels in the README's pictures.</summary>
public sealed class PictureTestTitles() : TheoryData<string>(new PictureLabels("test"));
