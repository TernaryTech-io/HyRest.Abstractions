namespace HyRest.Cache;

/// <summary>
/// Caches OnBase configuration items (document types, keyword types, users and the like) by id and by name.
/// </summary>
/// <remarks>
/// Items are stored as copies, so changing a returned item never changes the cached one.
/// Pass a <c>prefix</c> to keep different users' items apart; HyRest uses the signed-in user.
/// </remarks>
public interface IOnBaseAppCache
{
    /// <summary>Returns the cached item, or calls <paramref name="factory"/>, caches its result and returns it.</summary>
    /// <param name="id">The item's id or name.</param>
    /// <param name="factory">Produces the item when it is not cached. A <see langword="null"/> result is not cached.</param>
    /// <param name="ct">Cancels the factory.</param>
    /// <param name="prefix">Partitions the cache, usually by user.</param>
    Task<T?> GetOrCreateAsync<T>(string id, Func<CancellationToken, ValueTask<T>> factory, CancellationToken ct = default, string? prefix = null)
        where T : class, IOnBaseCacheable;

    /// <inheritdoc cref="GetOrCreateAsync{T}(string, Func{CancellationToken, ValueTask{T}}, CancellationToken, string?)"/>
    Task<T?> GetOrCreateAsync<T>(long id, Func<CancellationToken, ValueTask<T>> factory, CancellationToken ct = default, string? prefix = null)
        where T : class, IOnBaseCacheable
        => GetOrCreateAsync(id.ToString(), factory, ct, prefix);

    /// <summary>Caches <paramref name="item"/> under its id and, when it has one, its name.</summary>
    Task SetAsync<T>(T item, CancellationToken ct = default, string? prefix = null)
        where T : class, IOnBaseCacheable;

    /// <summary>Removes <paramref name="item"/>, under both its id and its name.</summary>
    Task RemoveAsync<T>(T item, CancellationToken ct = default, string? prefix = null)
        where T : class, IOnBaseCacheable;

    /// <summary>Looks up an item by id or name.</summary>
    /// <returns>Whether it was found, and a copy of it.</returns>
    Task<(bool, T?)> TryGetValueAsync<T>(string id, CancellationToken ct = default, string? prefix = null)
        where T : class, IOnBaseCacheable;

    /// <summary>Whether an item with this id or name is cached.</summary>
    Task<bool> ExistsAsync<T>(string id, CancellationToken ct = default, string? prefix = null)
        where T : class, IOnBaseCacheable;

    /// <summary>Synchronous <see cref="TryGetValueAsync{T}"/>.</summary>
    bool TryGetValue<T>(string id, out T? result, string? prefix = null)
        where T : class, IOnBaseCacheable;
}
