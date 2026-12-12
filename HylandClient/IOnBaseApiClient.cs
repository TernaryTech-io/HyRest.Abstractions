using System.Net;

namespace HyRest;

/// <summary>The HTTP client for the OnBase API server, and the view of the current OnBase session.</summary>
public interface IOnBaseApiClient : IHylandApiClient
{
    /// <summary>The cookie jar holding the current caller's OnBase session cookie.</summary>
    CookieContainer CookieContainer { get; }

    /// <summary>Whether there is an OnBase session cookie that has not expired.</summary>
    bool IsActive { get; }

    /// <summary>Starts a session when there is none, otherwise sends a heartbeat to extend it.</summary>
    Task RefreshSessionAsync();
}
