using ShoppingListWeb.Services;
using Xunit;

namespace ShoppingListWeb.Tests;

public class ShoppingListServiceTests
{
    private readonly ShoppingListService _service = new();

    [Fact]
    public void AddItem_ValidInput_AppearsInList()
    {
        _service.AddItem("Süt", 2, "litre");

        var items = _service.GetAll();
        Assert.Single(items);
        Assert.Equal("Süt", items[0].Name);
        Assert.Equal(2, items[0].Quantity);
    }

    [Fact]
    public void AddItem_EmptyName_NotAdded()
    {
        _service.AddItem("", 1, "adet");

        Assert.Empty(_service.GetAll());
    }

    [Fact]
    public void AddItem_NoUnit_DefaultsToAdet()
    {
        _service.AddItem("Ekmek", 1, "");

        Assert.Equal("adet", _service.GetAll()[0].Unit);
    }

    [Fact]
    public void TogglePurchased_MarksItemAsDone()
    {
        _service.AddItem("Yoğurt", 1, "adet");
        var id = _service.GetAll()[0].Id;

        _service.TogglePurchased(id);

        Assert.True(_service.GetAll()[0].IsPurchased);
    }

    [Fact]
    public void TogglePurchased_TogglesBackToFalse()
    {
        _service.AddItem("Peynir", 1, "adet");
        var id = _service.GetAll()[0].Id;
        _service.TogglePurchased(id);

        _service.TogglePurchased(id);

        Assert.False(_service.GetAll()[0].IsPurchased);
    }

    [Fact]
    public void GetFiltered_Pending_ReturnsOnlyUnpurchased()
    {
        _service.AddItem("Elma", 1, "kg");
        _service.AddItem("Armut", 1, "kg");
        _service.TogglePurchased(_service.GetAll()[0].Id);

        var pending = _service.GetFiltered("pending", "");

        Assert.Single(pending);
        Assert.Equal("Armut", pending[0].Name);
    }

    [Fact]
    public void GetFiltered_Search_ReturnsMatchingItems()
    {
        _service.AddItem("Elma", 2, "kg");
        _service.AddItem("Elmalı turta", 1, "adet");
        _service.AddItem("Süt", 1, "litre");

        var results = _service.GetFiltered("all", "elma");

        Assert.Equal(2, results.Count);
    }

    [Fact]
    public void RemoveItem_RemovesCorrectItem()
    {
        _service.AddItem("A", 1, "adet");
        _service.AddItem("B", 1, "adet");
        var id = _service.GetAll()[0].Id;

        _service.RemoveItem(id);

        Assert.Single(_service.GetAll());
        Assert.Equal("B", _service.GetAll()[0].Name);
    }

    [Fact]
    public void ClearPurchased_RemovesOnlyDoneItems()
    {
        _service.AddItem("Kalan", 1, "adet");
        _service.AddItem("Alınan", 1, "adet");
        _service.TogglePurchased(_service.GetAll()[1].Id);

        _service.ClearPurchased();

        Assert.Single(_service.GetAll());
        Assert.Equal("Kalan", _service.GetAll()[0].Name);
    }

    [Fact]
    public void GetSummary_ReturnsCorrectCounts()
    {
        _service.AddItem("A", 1, "adet");
        _service.AddItem("B", 1, "adet");
        _service.AddItem("C", 1, "adet");
        _service.TogglePurchased(_service.GetAll()[0].Id);

        var (total, pending, done) = _service.GetSummary();

        Assert.Equal(3, total);
        Assert.Equal(2, pending);
        Assert.Equal(1, done);
    }
}
