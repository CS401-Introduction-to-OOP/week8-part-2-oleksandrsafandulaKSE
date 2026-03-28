namespace Week8;

public class DataContainer<T> where T : DataItem
{
    private readonly List<T> _items = new();

    public void AddItem(T item)
    {   
        _items.Add(item);
        Console.WriteLine("Item was added");
    }

    public long GetTotalSize()
    {
        return _items.Sum(x => x.GetSize());
    }
}