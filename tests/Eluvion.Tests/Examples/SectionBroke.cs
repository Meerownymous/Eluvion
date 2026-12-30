namespace Eluvion.Tests.Examples;

/// <summary>Exception thrown inside a section, different from anything the library throws.</summary>
public sealed class SectionBroke(string message) : Exception(message)
{ }
