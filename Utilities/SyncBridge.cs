namespace HyRest.Utilities;

/// <summary>
/// Runs HyRest's asynchronous operations for the library's synchronous convenience members
/// (<c>GetDocumentById</c>, lazy properties such as <c>Document.KeywordCollection</c>, and so on).
/// </summary>
/// <remarks>
/// The work runs on the thread pool, so blocking never deadlocks a caller that has a single-threaded
/// synchronization context (WinForms, WPF, classic ASP.NET). Failures are rethrown as their original
/// exception rather than wrapped in an <see cref="AggregateException"/>, and running out of time throws a
/// <see cref="TimeoutException"/> instead of returning an empty or partial result.
/// </remarks>
public static class SyncBridge
{
    /// <summary>Runs <paramref name="work"/> and blocks until it completes.</summary>
    /// <param name="work">The operation. Its token is cancelled when <paramref name="timeout"/> elapses.</param>
    /// <param name="timeout">How long to wait before giving up.</param>
    /// <exception cref="TimeoutException">The operation did not finish within <paramref name="timeout"/>.</exception>
    public static T Run<T>(Func<CancellationToken, Task<T>> work, TimeSpan timeout)
    {
        using var cts = new CancellationTokenSource(timeout);
        try
        {
            return Task.Run(() => work(cts.Token), cts.Token).WaitAsync(timeout).GetAwaiter().GetResult();
        }
        catch (Exception ex) when (ex is TimeoutException || (ex is OperationCanceledException && cts.IsCancellationRequested))
        {
            throw new TimeoutException($"The operation did not complete within {timeout.TotalSeconds:0.#} seconds.", ex);
        }
    }

    /// <summary>Runs <paramref name="work"/> and blocks until it completes.</summary>
    /// <param name="work">The operation. Its token is cancelled when <paramref name="timeout"/> elapses.</param>
    /// <param name="timeout">How long to wait before giving up.</param>
    /// <exception cref="TimeoutException">The operation did not finish within <paramref name="timeout"/>.</exception>
    public static void Run(Func<CancellationToken, Task> work, TimeSpan timeout)
        => Run<bool>(async ct => { await work(ct).ConfigureAwait(false); return true; }, timeout);
}
