namespace Eluvion.Tests.Examples;

/// <summary>A timeout as HttpClient throws it: a cancellation with a TimeoutException inside.</summary>
public sealed class LateAnswerException() : TaskCanceledException("late", new TimeoutException())
{ }
