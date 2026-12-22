namespace Eluvion.Tests.Examples;

/// <summary>Requests that get no answer and end with their cancellation.</summary>
public sealed class UnansweredRequests : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        await Task.Delay(Timeout.Infinite, ct);
        return new HttpResponseMessage();
    }
}
