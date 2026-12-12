using System.Collections;

namespace HyRest.OnBase;

/// <summary>
/// A thread-safe, read-only view over a list of models, such as the values of a keyword, that hands out wrapper items.
/// </summary>
/// <remarks>
/// Queries take a snapshot of the models under the lock, so the results never change while a caller enumerates them.
/// </remarks>
/// <typeparam name="TItem">The wrapper type handed out.</typeparam>
/// <typeparam name="TModel">The model type stored.</typeparam>
public abstract class ValueCollection<TItem, TModel> : IReadOnlyCollection<TItem>
{
    /// <summary>Guards <see cref="_items"/>; hold it while changing the list.</summary>
    protected readonly object _lock = new();

    /// <summary>The models, shared with the owning model so changes are sent back to OnBase.</summary>
    protected readonly ICollection<TModel> _items;

    /// <summary>Creates the view over <paramref name="values"/>.</summary>
    protected ValueCollection(ICollection<TModel> values)
    {
        _items = values;
    }

    /// <summary>Turns a wrapper item back into its model.</summary>
    protected abstract TModel ToModel(TItem item);

    /// <summary>Wraps a model.</summary>
    protected abstract TItem FromModel(TModel model);

    /// <inheritdoc />
    public int Count
    {
        get { lock (_lock) return _items.Count; }
    }

    /// <summary>The item at <paramref name="index"/>, or the default if the index is out of range.</summary>
    public TItem? ElementAtOrDefault(int index)
    {
        var models = Snapshot();
        return index >= 0 && index < models.Length ? FromModel(models[index]) : default;
    }

    /// <summary>The item at <paramref name="index"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The index is out of range.</exception>
    public TItem ElementAt(int index) => FromModel(Snapshot()[index]);

    /// <summary>The first item whose model matches, or the default.</summary>
    public TItem? FirstOrDefault(Func<TModel, bool> predicate)
        => Snapshot().Where(predicate).Select(FromModel).FirstOrDefault();

    /// <summary>The first item whose model matches.</summary>
    /// <exception cref="InvalidOperationException">No model matches.</exception>
    public TItem First(Func<TModel, bool> predicate) => FromModel(Snapshot().First(predicate));

    /// <summary>The last item whose model matches.</summary>
    /// <exception cref="InvalidOperationException">No model matches.</exception>
    public TItem Last(Func<TModel, bool> predicate) => FromModel(Snapshot().Last(predicate));

    /// <summary>The last item whose model matches, or the default.</summary>
    public TItem? LastOrDefault(Func<TModel, bool> predicate)
        => Snapshot().Where(predicate).Select(FromModel).LastOrDefault();

    /// <summary>Whether every model matches.</summary>
    public bool All(Func<TModel, bool> predicate) => Snapshot().All(predicate);

    /// <summary>Whether any model matches.</summary>
    public bool Any(Func<TModel, bool> predicate) => Snapshot().Any(predicate);

    /// <summary>The items whose models match, as a list taken now.</summary>
    public IEnumerable<TItem> Where(Func<TModel, bool> predicate)
        => Snapshot().Where(predicate).Select(FromModel).ToList();

    /// <summary>The items, as a list taken now.</summary>
    public List<TItem> ToList() => Snapshot().Select(FromModel).ToList();

    /// <summary>The items, as an array taken now.</summary>
    public TItem[] ToArray() => Snapshot().Select(FromModel).ToArray();

    /// <inheritdoc />
    public IEnumerator<TItem> GetEnumerator() => ((IEnumerable<TItem>)ToList()).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private TModel[] Snapshot()
    {
        lock (_lock)
            return _items.ToArray();
    }
}
