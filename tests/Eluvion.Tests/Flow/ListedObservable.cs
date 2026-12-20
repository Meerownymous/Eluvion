namespace Eluvion.Tests.Flow;

/// <summary>An observable that writes each subscriber into a list, so a test speaks to them itself.</summary>
public sealed class ListedObservable<T>(IList<IObserver<T>> subscribers, IDisposable subscription) : IObservable<T>
{
    /// <summary>An observable whose subscription releases nothing.</summary>
    public ListedObservable(IList<IObserver<T>> subscribers) : this(subscribers, new MemoryStream())
    { }

    public IDisposable Subscribe(IObserver<T> observer)
    {
        subscribers.Add(observer);
        return subscription;
    }
}
