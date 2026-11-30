namespace Eluvion.Tests.Examples;

/// <summary>A failure a test raises from inside a section, distinct from anything the library throws.</summary>
public sealed class SectionBroke(string message) : Exception(message)
{ }
