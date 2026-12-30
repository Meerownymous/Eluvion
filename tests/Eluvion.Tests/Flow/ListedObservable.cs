namespace Eluvion.Tests.Flow;

/// <summary>Observable that adds each subscriber to the given list.</summary>
public sealed class ListedObservable<T>(IList<IObserver<T>> subscribers, IDisposable subscription) : IObservable<T>
{
    /// <summary>Observable whose subscription releases nothing.</summary>
    public ListedObservable(IList<IObserver<T>> subscribers) : this(subscribers, new MemoryStream())
    { }

    public IDisposable Subscribe(IObserver<T> observer)
    {
        subscribers.Add(observer);
        return subscription;
    }
}
