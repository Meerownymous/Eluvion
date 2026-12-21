using Xunit;

namespace Orders.Tests.Readme;

/// <summary>The titles on the test labels of the pictures of the README.</summary>
public sealed class PictureTestTitles() : TheoryData<string>(
    new PictureLabels("test")
);
