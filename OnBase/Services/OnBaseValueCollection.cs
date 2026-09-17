using System.Collections;

namespace HyRest.OnBase;

public abstract class ValueCollection<TItem,TModel> : IReadOnlyCollection<TItem>
{
    protected object _lock = new object();
    protected readonly ICollection<TModel> _items;
    protected abstract TModel ToModel(TItem item);
    protected abstract TItem? FromModel(TModel? model);
    protected ValueCollection(ICollection<TModel> values)
    {
        _items = values;
    }
    public int Count => _items.Count();
    public TItem? ElementAtOrDefault(int index)
    {
        lock(_lock)
        {
            return FromModel(_items.ElementAtOrDefault(index));
        }        
    }
    public TItem ElementAt(int index)
    {
        lock (_lock)
        {
            return FromModel(_items.ElementAt(index));
        }
    }
    public TItem? FirstOrDefault(Func<TModel, bool> predicate)
    {
        lock (_lock)
        {
            return FromModel(_items.FirstOrDefault(predicate));
        }
    }
    public TItem First(Func<TModel, bool> predicate)
    {
        lock (_lock)
        {
            return FromModel(_items.First(predicate));
        }
    }
    public TItem Last(Func<TModel, bool> predicate)
    {
        lock (_lock)
        {
            return FromModel(_items.Last(predicate));
        }
    }
    public TItem? LastOrDefault(Func<TModel, bool> predicate)
    {
        lock (_lock)
        {
            return FromModel(_items.LastOrDefault(predicate));
        }
    }
    public bool All(Func<TModel, bool> predicate)
    {
        lock (_lock)
        {
            return _items.All(predicate);
        }
    }
    public bool Any(Func<TModel, bool> predicate)
    {
        lock (_lock)
        {
            return _items.Any(predicate);
        }
    }
    public IEnumerable<TItem> Where(Func<TModel, bool> predicate)
    {
        lock (_lock)
        {
            return _items.Where(predicate).Select(t => FromModel(t));
        }
    }
    public List<TItem> ToList()
    {
        lock (_lock)
        {
            return _items.Select(t => FromModel(t)).ToList();
        }
    }
    //public void Sort(Comparison<TModel> comparison)
    //{
    //    lock (_lock)
    //    {
    //        _items.Sort(comparison);
    //    }
    //}
    //public IEnumerable<IGrouping<TKey, TItem>> GroupBy<TKey>(Func<TItem, TKey> selector)
    //{
    //    lock (_lock)
    //    {
    //        return _items.GroupBy(selector);
    //    }
    //}
    //public IEnumerable<TItem> DistinctBy<TKey>(Func<TItem, TKey> selector)
    //{
    //    lock (_lock)
    //    {
    //        return _items.DistinctBy(selector);
    //    }

    //}
    public TItem[] ToArray()
    {
        lock (_lock)
        {
            return _items.Select(t => FromModel(t)).ToArray();
        }
    }
    public IEnumerator<TItem> GetEnumerator()
        => _items.Select(t => FromModel(t)).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator()
    => GetEnumerator();
}

