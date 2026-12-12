namespace HyRest;

/// <summary>
/// Base class for the item models of the REST API: documents, keyword types, users and so on.
/// </summary>
public abstract class OnBaseItem : HylandBase, IOnBaseItem
{
    /// <summary>The item's id. Every item OnBase returns has one; it is unset only on a model being built for a request.</summary>
    public virtual string Id { get; set; } = null!;

    /// <summary>The item's display name, when the item has one.</summary>
    public virtual string? Name { get; set; }

    /// <summary>The item's system name, when the item has one.</summary>
    public virtual string? SystemName { get; set; }
}

/// <summary>
/// Base interface for all model Items, like Document, Keywords, etc.
/// </summary>
public interface IOnBaseItem : IOnBaseCacheable
{

}