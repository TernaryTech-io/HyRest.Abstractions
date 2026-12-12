namespace HyRest;

/// <summary>
/// A collection of OnBase configuration items (document types, keyword types, WorkView classes and so on)
/// that is fetched from OnBase on first use and can be looked up by id, name or system name.
/// </summary>
/// <typeparam name="TModule">The module the collection belongs to.</typeparam>
/// <typeparam name="TItem">The item type.</typeparam>
public abstract class OnBaseItemTypeCollectionService<TModule, TItem> : OnBaseCollectionService<TModule,TItem>, IOnBaseItemTypeCollectionService
    where TModule : class, IOnBaseModule
    where TItem : class, IOnBaseItemTypeService
{
    private readonly SemaphoreSlim _loadGate = new(1, 1);
    private readonly HashSet<long> _detailed = [];
    private volatile bool _loaded;

    /// <summary>Creates the collection; nothing is fetched until it is first used.</summary>
    protected OnBaseItemTypeCollectionService(TModule module) : base(module)
    {
    }

    /// <summary>The module the collection belongs to.</summary>
    internal protected new TModule Module => (TModule)base.Module;

    /// <summary>Looks up an item by id; see <see cref="Find(string)"/>.</summary>
    public TItem? this[long id] => Find(id);

    /// <summary>Looks up an item by id, name or system name; see <see cref="Find(string)"/>.</summary>
    public TItem? this[string identifier] => Find(identifier);

    /// <summary>Looks up an item by id; see <see cref="Find(string)"/>.</summary>
    public TItem? Find(long id) => Find(id.ToString());

    /// <summary>
    /// Looks up an item by id, name or system name, and returns it with its full details.
    /// </summary>
    /// <param name="identifier">The id, name or system name.</param>
    /// <returns>The item, or <see langword="null"/> if OnBase has no such item or the user cannot see it.</returns>
    public TItem? Find(string identifier) => Sync(ct => FindAsync(identifier, ct));

    /// <summary>
    /// Looks up an item by id, name or system name, and returns it with its full details.
    /// </summary>
    /// <param name="identifier">The id, name or system name.</param>
    /// <param name="token">Cancels the lookup.</param>
    /// <returns>The item, or <see langword="null"/> if OnBase has no such item or the user cannot see it.</returns>
    public async Task<TItem?> FindAsync(string identifier, CancellationToken token = default)
    {
        await EnsureLoadedAsync(token).ConfigureAwait(false);
        var item = Match(identifier);
        if (item is null)
            return null;
        lock (_detailed)
        {
            if (_detailed.Contains(item.Id))
                return item;
        }
        var detailed = await GetOne(item.Id.ToString(), token).ConfigureAwait(false);
        if (detailed is null)
            return item;
        Replace(detailed);
        lock (_detailed)
            _detailed.Add(detailed.Id);
        return detailed;
    }

    /// <summary>Fetches the collection if needed, and returns a snapshot of its items.</summary>
    /// <param name="token">Cancels the fetch.</param>
    public async Task<IReadOnlyList<TItem>> ToListAsync(CancellationToken token = default)
    {
        await EnsureLoadedAsync(token).ConfigureAwait(false);
        return Snapshot();
    }

    /// <summary>Discards the fetched items, so the next use fetches them again.</summary>
    public void Reset()
    {
        lock (SyncRoot)
        {
            _items.Clear();
            _loaded = false;
        }
        lock (_detailed)
            _detailed.Clear();
    }

    /// <inheritdoc />
    protected override void EnsureLoaded()
    {
        if (!_loaded)
            Sync(EnsureLoadedAsync);
    }

    /// <summary>Fetches the collection unless it has been fetched already.</summary>
    protected async Task EnsureLoadedAsync(CancellationToken token)
    {
        if (_loaded)
            return;
        await _loadGate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            if (!_loaded)
            {
                await GetCollection(token).ConfigureAwait(false);
                _loaded = true;
            }
        }
        finally
        {
            _loadGate.Release();
        }
    }

    /// <summary>Adds <paramref name="item"/>, replacing any item with the same id.</summary>
    protected void AddOrUpdate(TItem item) => Replace(item);

    private void Replace(TItem item)
    {
        lock (SyncRoot)
        {
            int index = _items.FindIndex(i => i.Id == item.Id);
            if (index >= 0)
                _items[index] = item;
            else
                _items.Add(item);
        }
    }

    // Matches on the underlying model, so lazily populated properties are never triggered by a lookup.
    private TItem? Match(string identifier)
    {
        TItem[] items;
        lock (SyncRoot)
            items = _items.ToArray();
        return items.FirstOrDefault(i => i.Id.ToString() == identifier)
            ?? items.FirstOrDefault(i => RawName(i) == identifier || RawSystemName(i) == identifier);
    }

    private static string? RawName(TItem item) => item is IModelIdentity m ? m.ModelName : item.Name;
    private static string? RawSystemName(TItem item) => item is IModelIdentity m ? m.ModelSystemName : item.SystemName;

    /// <summary>Fetches every item and adds it with <see cref="OnBaseCollectionService{TModule,TItem}.Add"/>.</summary>
    /// <remarks>Must not query this collection; see <see cref="OnBaseCollectionService{TModule,TItem}.EnsureLoaded"/>.</remarks>
    protected abstract Task GetCollection(CancellationToken token = default);

    /// <summary>Fetches one item with its full details.</summary>
    protected abstract Task<TItem?> GetOne(string id, CancellationToken token = default);

    IOnBaseItemTypeService? IOnBaseItemTypeCollectionService.Find(string identifier)
        => Find(identifier);
}

/// <summary>
/// Base Rest Service interface for Item Type Collections, like DocumentTypes, Keyword Types, etc
/// </summary>
public interface IOnBaseItemTypeCollectionService : IOnBaseRestService
{
    /// <summary>Looks up an item by id, name or system name.</summary>
    IOnBaseItemTypeService? Find(string identifier);
}

/// <summary>The name and system name as OnBase returned them, without triggering any lazy loading.</summary>
internal interface IModelIdentity
{
    string? ModelName { get; }
    string? ModelSystemName { get; }
}
