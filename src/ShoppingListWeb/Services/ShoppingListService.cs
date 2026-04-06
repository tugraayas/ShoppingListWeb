using ShoppingListWeb.Models;

namespace ShoppingListWeb.Services;

// Konsoldan tanıdık gelecek — aynı mantık, Blazor'a uyarlandı
public class ShoppingListService
{
    private readonly List<ShoppingItem> _items = new();
    private int _nextId = 1;

    public event Action? OnChange;

    public IReadOnlyList<ShoppingItem> GetAll() => _items.AsReadOnly();

    public IReadOnlyList<ShoppingItem> GetFiltered(string filter, string search)
    {
        var query = _items.AsEnumerable();

        query = filter switch
        {
            "pending"  => query.Where(i => !i.IsPurchased),
            "done"     => query.Where(i => i.IsPurchased),
            _          => query
        };

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(i => i.Name.Contains(search, StringComparison.OrdinalIgnoreCase));

        return query.ToList().AsReadOnly();
    }

    public void AddItem(string name, int quantity, string unit)
    {
        if (string.IsNullOrWhiteSpace(name)) return;

        _items.Add(new ShoppingItem
        {
            Id       = _nextId++,
            Name     = name.Trim(),
            Quantity = quantity,
            Unit     = string.IsNullOrWhiteSpace(unit) ? "adet" : unit.Trim()
        });

        Notify();
    }

    public void TogglePurchased(int id)
    {
        var item = _items.FirstOrDefault(i => i.Id == id);
        if (item is null) return;
        item.IsPurchased = !item.IsPurchased;
        Notify();
    }

    public void RemoveItem(int id)
    {
        _items.RemoveAll(i => i.Id == id);
        Notify();
    }

    public void ClearPurchased()
    {
        _items.RemoveAll(i => i.IsPurchased);
        Notify();
    }

    public (int Total, int Pending, int Done) GetSummary()
    {
        var done = _items.Count(i => i.IsPurchased);
        return (_items.Count, _items.Count - done, done);
    }

    private void Notify() => OnChange?.Invoke();
}
