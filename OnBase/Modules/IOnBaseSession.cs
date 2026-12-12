namespace HyRest.OnBase.Session;

/// <summary>The lifetime of the OnBase session, which holds the license the app consumes.</summary>
public interface IOnBaseSession : IOnBaseModule
{
    /// <summary>Starts the session.</summary>
    Task InitiateAsync(CancellationToken token = default);

    /// <summary>Starts the session.</summary>
    void Initiate();

    /// <summary>Extends the session.</summary>
    Task HeartbeatAsync(CancellationToken token = default);

    /// <summary>Extends the session.</summary>
    void Heartbeat();

    /// <summary>Ends the session and releases its license.</summary>
    Task DisconnectAsync(CancellationToken token = default);

    /// <summary>Ends the session and releases its license.</summary>
    void Disconnect();

    /// <summary>The session cookie, or <see langword="null"/> when there is no session.</summary>
    ISessionCookie? Cookie { get; }

    /// <summary>Whether there is a session cookie that has not expired.</summary>
    bool IsActive { get; }
}

/// <summary>The OnBase session cookie.</summary>
public interface ISessionCookie
{
    /// <summary>The session id.</summary>
    string SessionId { get; }

    /// <summary>When the cookie expires.</summary>
    DateTime Expiration { get; }

    /// <summary>Whether the cookie has expired.</summary>
    public bool Expired { get; }
}
