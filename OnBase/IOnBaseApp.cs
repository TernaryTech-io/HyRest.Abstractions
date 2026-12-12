using Microsoft.Extensions.Logging;

namespace HyRest;


/// <summary>Base class for <see cref="IOnBaseApp"/> implementations.</summary>
public abstract class OnBaseAppBase : IOnBaseApp
{
    private IHylandClientOptions _options;
    private ILogger<IOnBaseApp> _logger;
    private IOnBaseClientFactory _clientFactory;
    /// <summary>Creates the app; derived constructors set the modules.</summary>
    public OnBaseAppBase(ILogger<IOnBaseApp> logger, IOnBaseClientFactory clientFactory)
    {
        _logger = logger;
        _clientFactory = clientFactory;
        _options = _clientFactory.ClientOptions;

    }
    /// <summary>Creates the HTTP clients the app uses.</summary>
    public virtual IOnBaseClientFactory ClientFactory => _clientFactory;
    /// <inheritdoc />
    public virtual IHylandClientOptions ClientOptions => _options;
    IHylandClientFactory IHyRestApp.ClientFactory => _clientFactory;
    /// <summary>The app's logger.</summary>
    public virtual ILogger<IOnBaseApp> Logger => _logger;
    ILogger IHyRestApp.Logger => _logger;
    /// <inheritdoc />
    public virtual IOnBaseSession Session { get; protected set; } = null!;
    /// <inheritdoc />
    public virtual IOnBaseCore Core { get; protected set; } = null!;
    /// <inheritdoc />
    public virtual IOnBaseWorkView WorkView { get; protected set; } = null!;
    /// <inheritdoc />
    public virtual IOnBaseWorkflow Workflow { get; protected set; } = null!;
    /// <inheritdoc />
    public virtual IOnBaseAdministration Administration { get; protected set; } = null!;
    /// <inheritdoc />
    public abstract bool IsConnected { get; }
}

/// <summary>
/// A connection to OnBase through the REST API server, grouped by product module.
/// </summary>
/// <remarks>
/// Create one with <c>OnBaseAppBuilder</c>, or register one with the <c>AddHylandApp</c> extensions.
/// A singleton app shares one OnBase session; a scoped app opens a session for its scope and closes it when disposed.
/// </remarks>
public interface IOnBaseApp : IHyRestApp
{
    /// <summary>The OnBase session: connect, keep alive and disconnect.</summary>
    IOnBaseSession Session { get; }
    /// <summary>Document management: documents, document and keyword types, queries.</summary>
    IOnBaseCore Core { get; }
    /// <summary>WorkView applications, classes, filters and objects.</summary>
    IOnBaseWorkView WorkView { get; }
    /// <summary>Workflow life cycles, queues, work items and tasks.</summary>
    IOnBaseWorkflow Workflow { get; }
    /// <summary>Administration: users and other configuration.</summary>
    IOnBaseAdministration Administration { get; }
}