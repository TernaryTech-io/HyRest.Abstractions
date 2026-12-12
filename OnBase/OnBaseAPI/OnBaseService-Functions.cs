using HyRest.Utilities;
using Refit;

namespace HyRest.OnBase.ApiServices;

public abstract partial class OnBaseService<TApi> : IOnBaseService
    where TApi : class, IHylandRestAPI
{
    /// <summary>The configured request timeout.</summary>
    protected TimeSpan TimeOut => TimeSpan.FromSeconds(ClientFactory.ClientOptions.RequestTimeOut);

    /// <summary>
    /// Sends a request built by <paramref name="call"/> and returns its content; see <see cref="ApiCall"/> for the response rules.
    /// </summary>
    /// <param name="call">Builds the request from the API client. It is not invoked if <paramref name="token"/> is already cancelled.</param>
    /// <param name="token">Cancels the request.</param>
    /// <returns>The response content, or <see langword="null"/> when the server answered 404.</returns>
    public Task<TOut?> Run<TOut>(Func<TApi, Task<ApiResponse<TOut>>> call, CancellationToken token = default)
        where TOut : class
        => ApiCall.SendAsync(() => call(Api), Logger, token);

    /// <summary>
    /// Sends a request built by <paramref name="call"/> that returns no content; see <see cref="ApiCall"/> for the response rules.
    /// </summary>
    /// <param name="call">Builds the request from the API client. It is not invoked if <paramref name="token"/> is already cancelled.</param>
    /// <param name="token">Cancels the request.</param>
    /// <returns><see langword="true"/> on success, <see langword="false"/> when the server answered 404.</returns>
    public Task<bool> Run(Func<TApi, Task<IApiResponse>> call, CancellationToken token = default)
        => ApiCall.SendAsync(() => call(Api), Logger, token);
}
