using Microsoft.Extensions.Logging;

namespace HyRest;

/// <summary>A connected HyRest application: the root object for one set of credentials.</summary>
public interface IHyRestApp
{
    /// <summary>How long a synchronous call may take before it throws <see cref="TimeoutException"/>.</summary>
    public TimeSpan RequestTimeOut => TimeSpan.FromSeconds(ClientOptions.RequestTimeOut);
    /// <summary>Creates the HTTP clients the app uses.</summary>
    IHylandClientFactory ClientFactory { get; }
    /// <summary>The server URLs and client settings.</summary>
    IHylandClientOptions ClientOptions { get; }
    /// <summary>The app's logger.</summary>
    ILogger Logger { get; }
    /// <summary>Whether the app holds a live session.</summary>
    bool IsConnected { get; }
}
