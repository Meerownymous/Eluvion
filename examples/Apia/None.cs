namespace Apia;

/// <summary>Answer of a lookup that found nothing, with what it was looking for.</summary>
public readonly record struct None(Type Sought);
