
using System.Text.Json.Serialization;
using Ternary.Data.Conversion.Extensions;

namespace HyRest;

/// <summary>
/// Base class for HyRest objects that wrap an OnBase item model, such as a document or a keyword.
/// </summary>
/// <typeparam name="TModule">The module the items belong to.</typeparam>
/// <typeparam name="TItem">The model type wrapped.</typeparam>
public abstract class OnBaseItemService<TModule,TItem> : OnBaseRestService, IOnBaseItemService
    where TModule : class, IOnBaseModule
    where TItem : class, IOnBaseItem
{
    private TItem _item;
    protected OnBaseItemService(TModule module, TItem item) : base(module)
    {
        _item = item;
    }
    internal new protected TModule Module => (TModule)base.Module;
    internal protected TItem Item => _item;
    [JsonPropertyOrder(-3)]
    public virtual long Id => _item.Id.ConvertTo<long>();
    [JsonPropertyName("name")]
    public virtual string? Name { get; }
    [JsonPropertyName("systemName")]
    public virtual string? SystemName { get; }
    public virtual string? TypeId { get; }
    protected void ReplaceModel(TItem? model)
    {
        if(model != null)
            _item = model;
    }
}

/// <summary>
/// Base Rest Service interface for Item like Documents, Keywords, Notes.
/// </summary>
public interface IOnBaseItemService : IOnBaseIdentifiable
{
    string? Name { get; }
    string? SystemName { get; }
    string? TypeId { get; }
}