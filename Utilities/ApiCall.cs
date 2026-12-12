using System.Diagnostics;
using System.Net;
using Microsoft.Extensions.Logging;
using Refit;

namespace HyRest.Utilities;

/// <summary>
/// Sends a Refit request and applies HyRest's response rules in one place, for every Hyland API.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>A successful response returns its deserialized content.</item>
/// <item><c>404 Not Found</c> returns <see langword="null"/>, so lookups of missing items read naturally.</item>
/// <item>Every other failure throws: the <see cref="ApiException"/> Refit produced, which carries the status code and body,
/// or the <see cref="ApiRequestException"/> raised when no response was received.</item>
/// <item>Cancellation is checked before the request is created, so a cancelled token never sends anything.</item>
/// </list>
/// </remarks>
public static class ApiCall
{
    /// <summary>Sends a request that returns content.</summary>
    /// <typeparam name="TOut">The type the response body is deserialized to.</typeparam>
    /// <param name="call">Creates and sends the request. It is not invoked if <paramref name="token"/> is already cancelled.</param>
    /// <param name="logger">Receives timing and failure diagnostics.</param>
    /// <param name="token">Cancels the request, or stops waiting for it.</param>
    /// <returns>The response content, or <see langword="null"/> when the server answered 404.</returns>
    public static async Task<TOut?> SendAsync<TOut>(Func<Task<ApiResponse<TOut>>> call, ILogger logger, CancellationToken token = default)
        where TOut : class
    {
        token.ThrowIfCancellationRequested();
        var stopwatch = Stopwatch.StartNew();
        var response = await call().WaitAsync(token).ConfigureAwait(false);
        if (!Accept(response, logger, stopwatch, typeof(TOut).Name))
            return null;
        if (response.Content is HylandBase model && response.Headers is { } headers)
        {
            foreach (var header in headers)
                model.AdditionalProperties[header.Key] = header.Value;
        }
        return response.Content;
    }

    /// <summary>Sends a request whose response has no content worth reading.</summary>
    /// <param name="call">Creates and sends the request. It is not invoked if <paramref name="token"/> is already cancelled.</param>
    /// <param name="logger">Receives timing and failure diagnostics.</param>
    /// <param name="token">Cancels the request, or stops waiting for it.</param>
    /// <returns><see langword="true"/> on success; <see langword="false"/> when the server answered 404.</returns>
    public static async Task<bool> SendAsync(Func<Task<IApiResponse>> call, ILogger logger, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        var stopwatch = Stopwatch.StartNew();
        var response = await call().WaitAsync(token).ConfigureAwait(false);
        return Accept(response, logger, stopwatch, "no content");
    }

    /// <returns><see langword="true"/> for success, <see langword="false"/> for 404; throws for anything else.</returns>
    private static bool Accept(IApiResponse response, ILogger logger, Stopwatch stopwatch, string resultType)
    {
        stopwatch.Stop();
        var method = response.RequestMessage?.Method;
        var uri = response.RequestMessage?.RequestUri;
        var status = response.StatusCode is { } code ? (int)code : 0;

        if (response.IsSuccessful)
        {
            logger.LogDebug("{Method} {Uri} returned {Status} ({ResultType}) in {Elapsed} ms",
                method, uri, status, resultType, stopwatch.ElapsedMilliseconds);
            return true;
        }
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            logger.LogDebug("{Method} {Uri} returned 404 in {Elapsed} ms", method, uri, stopwatch.ElapsedMilliseconds);
            return false;
        }

        var error = response.Error;
        logger.LogWarning(error, "{Method} {Uri} failed with {Status} {Reason} in {Elapsed} ms",
            method, uri, status, response.ReasonPhrase, stopwatch.ElapsedMilliseconds);
        if (error is not null)
            throw error;
        throw new HttpRequestException($"{method} {uri} failed with status {status} {response.ReasonPhrase}.", null, response.StatusCode);
    }
}
