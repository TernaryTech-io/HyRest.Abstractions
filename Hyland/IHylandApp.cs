using Microsoft.Extensions.Logging;

namespace HyRest.Hyland;

/// <summary>Base class for apps that talk to Identity Server rather than OnBase.</summary>
public abstract class HylandAppBase : IHylandApp
{
    private IHylandClientOptions _options;
    private ILogger<IHylandApp> _logger;
    private IHylandClientFactory _clientFactory;
    /// <summary>Creates the app.</summary>
    public HylandAppBase(ILogger<IHylandApp> logger, IHylandClientFactory clientFactory)
    {
        _logger = logger;
        _clientFactory = clientFactory;
        _options = _clientFactory.ClientOptions;
    }
    /// <inheritdoc />
    public virtual IHylandClientFactory ClientFactory => _clientFactory;
    /// <inheritdoc />
    public virtual IHylandClientOptions ClientOptions => _options;
    /// <summary>The app's logger.</summary>
    public virtual ILogger<IHylandApp> Logger => _logger;
    ILogger IHyRestApp.Logger => _logger;
    /// <inheritdoc />
    public abstract bool IsConnected { get; }
}

/// <summary>An app that talks to Identity Server rather than OnBase.</summary>
public interface IHylandApp : IHyRestApp
{
    
}
