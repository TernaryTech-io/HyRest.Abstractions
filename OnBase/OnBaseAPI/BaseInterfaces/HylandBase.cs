using Refit;
using System.Text.Json.Serialization;

namespace HyRest.OnBase;

public interface IOnBaseCacheable : IHylandBase
{
    /// <summary>The id the cache keys the item by.</summary>
    string? Id { get; }
    /// <summary>The name the cache also keys the item by, if any.</summary>
    string? Name { get; }
    /// <summary>The system name, if any.</summary>
    string? SystemName { get; }
}

/// <summary>
/// Base abstract class for all Items including Model's
/// </summary>
public abstract class HylandBase : IHylandBase
{
    private IDictionary<string, object> _additionalProperties { get; set; } = new Dictionary<string, object>();

    [JsonIgnore]
    [JsonExtensionData]    
    public IDictionary<string, object> AdditionalProperties
    {
        get { return _additionalProperties ?? (_additionalProperties = new Dictionary<string, object>()); }
        set { _additionalProperties = value; }
    }
}

/// <summary>
/// Base interface for all Items including Model's
/// </summary>
public interface IHylandBase
{
    IDictionary<string, object> AdditionalProperties { get; set; }
}