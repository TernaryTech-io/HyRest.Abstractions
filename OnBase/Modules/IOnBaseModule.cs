using HyRest.OnBase.ApiServices;
using Microsoft.Extensions.Logging;

namespace HyRest;

/// <summary>Base class for an OnBase product module.</summary>
/// <typeparam name="TService">The service that calls the module's REST API.</typeparam>
public abstract class OnBaseModule<TService> : IOnBaseModule
    where TService : class, IOnBaseService
{
    /// <summary>Creates the module.</summary>
    protected OnBaseModule(IOnBaseApp app, TService service)
    {
        _app = app;
        _service = service;
    }
    private readonly TService _service;
    private readonly IOnBaseApp _app;
    /// <summary>The service that calls the module's REST API.</summary>
    public TService Service => _service;
    IOnBaseService IOnBaseModule.Service => Service;
    /// <summary>The app the module belongs to.</summary>
    public IOnBaseApp App => _app;
}

/// <summary>
/// Represents the base OnBase module, for Document Management, WorkView, etc
/// </summary>
public interface IOnBaseModule
{
    /// <summary>The app the module belongs to.</summary>
    IOnBaseApp App { get; }
    /// <summary>The service that calls the module's REST API.</summary>
    IOnBaseService Service { get; }
}