using System.Text.Json.Serialization;
using Ternary.Data.Conversion.Extensions;

namespace HyRest;

/// <summary>
/// Base class for OnBase configuration items such as document types and keyword types, wrapping the API model.
/// </summary>
/// <typeparam name="TModule">The module the item belongs to.</typeparam>
/// <typeparam name="TItem">The API model.</typeparam>
public abstract class OnBaseItemTypeService<TModule,TItem> : OnBaseRestService, IOnBaseItemTypeService, IModelIdentity
    where TModule : class, IOnBaseModule
    where TItem : class, IOnBaseItemType
{
    private TItem _item;

    /// <summary>Wraps <paramref name="item"/>.</summary>
    protected OnBaseItemTypeService(TModule module, TItem item) : base(module)
    {
        _item = item;
    }

    /// <summary>The module the item belongs to.</summary>
    internal protected new TModule Module => (TModule)base.Module;

    /// <summary>The API model.</summary>
    internal protected TItem Item => _item;

    /// <summary>The OnBase id, or 0 when the model has none.</summary>
    [JsonPropertyOrder(-3)]
    public virtual long Id => _item.Id != null ? _item.Id.ConvertTo<long>() : 0;

    /// <summary>The localized name.</summary>
    [JsonPropertyOrder(-2)]
    public virtual string? Name => _item.Name;

    /// <summary>The untranslated system name.</summary>
    [JsonPropertyOrder(-1)]
    public virtual string? SystemName => _item.SystemName;

    string? IModelIdentity.ModelName => _item.Name;
    string? IModelIdentity.ModelSystemName => _item.SystemName;

    /// <summary>Replaces the wrapped model, for example with a more detailed copy.</summary>
    protected void ReplaceModel(TItem model)
    {
        _item = model;
    }
}

/// <summary>
/// Base Rest Service interface for Item Types, like DocumentTypes, Keyword Types, etc
/// </summary>
public interface IOnBaseItemTypeService : IOnBaseIdentifiable
{
    /// <summary>The localized name.</summary>
    string? Name { get; }

    /// <summary>The untranslated system name.</summary>
    string? SystemName { get; }
}
