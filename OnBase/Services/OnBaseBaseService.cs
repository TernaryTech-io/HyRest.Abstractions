
using System.Text.Json.Serialization;

namespace HyRest;

/// <summary>
/// Base class for HyRest objects that wrap a model with no id or name of its own.
/// </summary>
/// <typeparam name="TModule">The module the items belong to.</typeparam>
/// <typeparam name="TGeneric">The model type wrapped.</typeparam>
public abstract class OnBaseBaseService<TModule, TGeneric> : OnBaseRestService, IOnBaseBaseService
    where TModule : class, IOnBaseModule
    where TGeneric : class, IOnBaseBase
{
    private TGeneric _item;
    protected OnBaseBaseService(TModule module, TGeneric item) : base(module)
    {
        _item = item;
    }
    internal new protected TModule Module => (TModule)base.Module;
    internal protected TGeneric Item => _item;
    protected void ReplaceModel(TGeneric? model)
    {
        if (model != null)
            _item = model;
    }
}

/// <summary>
/// Base Rest Service interface for Generic like Documents, Keywords, Notes.
/// </summary>
public interface IOnBaseBaseService : IOnBaseRestService
{
    
}