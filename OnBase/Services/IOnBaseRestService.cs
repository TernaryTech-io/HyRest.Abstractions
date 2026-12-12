using HyRest.Utilities;
using System.Collections;

namespace HyRest;

/// <summary>
/// A thread-safe, read-only collection of HyRest objects with the LINQ-style queries the library exposes.
/// </summary>
/// <remarks>
/// Every query works on a snapshot taken under a lock, so results stay valid even if the collection changes afterwards.
/// Collections that fetch their contents from OnBase do so on first use; see <see cref="EnsureLoaded"/>.
/// </remarks>
public abstract class OnBaseCollectionService<TModule,TItem> : OnBaseRestService, IReadOnlyCollection<TItem>
    where TModule : class, IOnBaseModule
    where TItem : class, IOnBaseRestService
{
    private readonly object _lock = new();

    /// <summary>The items. Lock on <see cref="SyncRoot"/> when touching this list directly.</summary>
    protected List<TItem> _items = [];

    /// <summary>Creates the collection.</summary>
    protected OnBaseCollectionService(TModule module)
        : base(module)
    {
    }

    /// <summary>The lock that guards <see cref="_items"/>.</summary>
    protected object SyncRoot => _lock;

    /// <summary>
    /// Called before every query. Collections backed by OnBase override this to fetch their contents once.
    /// Implementations must not query this same collection, or they would wait on themselves.
    /// </summary>
    protected virtual void EnsureLoaded() { }

    /// <summary>The number of items.</summary>
    public int Count
    {
        get
        {
            EnsureLoaded();
            lock (_lock)
                return _items.Count;
        }
    }

    /// <summary>Adds an item.</summary>
    protected void Add(TItem item)
    {
        lock (_lock)
            _items.Add(item);
    }

    /// <summary>A copy of the items as they are now.</summary>
    protected TItem[] Snapshot()
    {
        EnsureLoaded();
        lock (_lock)
            return _items.ToArray();
    }

    /// <summary>The first item that matches, or <see langword="null"/>.</summary>
    public TItem? FirstOrDefault(Func<TItem, bool> predicate) => Snapshot().FirstOrDefault(predicate);

    /// <summary>The first item that matches.</summary>
    /// <exception cref="InvalidOperationException">No item matches.</exception>
    public TItem First(Func<TItem, bool> predicate) => Snapshot().First(predicate);

    /// <summary>The last item that matches.</summary>
    /// <exception cref="InvalidOperationException">No item matches.</exception>
    public TItem Last(Func<TItem, bool> predicate) => Snapshot().Last(predicate);

    /// <summary>The last item that matches, or <see langword="null"/>.</summary>
    public TItem? LastOrDefault(Func<TItem, bool> predicate) => Snapshot().LastOrDefault(predicate);

    /// <summary>Whether every item matches.</summary>
    public bool All(Func<TItem, bool> predicate) => Snapshot().All(predicate);

    /// <summary>Whether any item matches.</summary>
    public bool Any(Func<TItem, bool> predicate) => Snapshot().Any(predicate);

    /// <summary>The items that match.</summary>
    public IEnumerable<TItem> Where(Func<TItem, bool> predicate) => Snapshot().Where(predicate).ToList();

    /// <summary>The items in a new list.</summary>
    public List<TItem> ToList() => Snapshot().ToList();

    /// <summary>Sorts the items in place.</summary>
    public void Sort(Comparison<TItem> comparison)
    {
        EnsureLoaded();
        lock (_lock)
            _items.Sort(comparison);
    }

    /// <summary>The items grouped by <paramref name="selector"/>.</summary>
    public IEnumerable<IGrouping<TKey, TItem>> GroupBy<TKey>(Func<TItem, TKey> selector) => Snapshot().GroupBy(selector).ToList();

    /// <summary>The items with duplicates by <paramref name="selector"/> removed.</summary>
    public IEnumerable<TItem> DistinctBy<TKey>(Func<TItem, TKey> selector) => Snapshot().DistinctBy(selector).ToList();

    /// <summary>The items in a new array.</summary>
    public TItem[] ToArray() => Snapshot();

    /// <summary>Enumerates a snapshot of the items.</summary>
    public IEnumerator<TItem> GetEnumerator() => ((IEnumerable<TItem>)Snapshot()).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>Base class for every HyRest object that belongs to an OnBase module.</summary>
public abstract class OnBaseRestService : IOnBaseRestService
{
    private readonly IOnBaseModule _module;

    /// <summary>Creates the object for <paramref name="module"/>.</summary>
    protected OnBaseRestService(IOnBaseModule module)
    {
        _module = module;
    }

    /// <summary>The client options of the app this object belongs to.</summary>
    internal protected IHylandClientOptions Options => _module.App.ClientOptions;

    /// <summary>The module this object belongs to.</summary>
    internal protected virtual IOnBaseModule Module => _module;

    /// <summary>
    /// Runs <paramref name="work"/> for a synchronous member, within the app's request timeout.
    /// Exceptions propagate unchanged; running out of time throws <see cref="TimeoutException"/>.
    /// </summary>
    protected T Sync<T>(Func<CancellationToken, Task<T>> work) => SyncBridge.Run(work, _module.App.RequestTimeOut);

    /// <inheritdoc cref="Sync{T}(Func{CancellationToken, Task{T}})"/>
    protected void Sync(Func<CancellationToken, Task> work) => SyncBridge.Run(work, _module.App.RequestTimeOut);

    /// <summary>This object as indented JSON.</summary>
    public virtual string? ToJson()
        => JsonUtility.Serialize(this);
}

/// <summary>
/// Unifies IOnBaseItemService &amp; IOnBaseItemType Service for Cache implementation
/// </summary>
public interface IOnBaseIdentifiable : IOnBaseRestService
{
    /// <summary>The OnBase id.</summary>
    long Id { get; }
}

/// <summary>
/// Base Rest Service interface for Items and Collections
/// </summary>
public interface IOnBaseRestService
{
    /// <summary>This object as indented JSON.</summary>
    string? ToJson();
}
