namespace ShoppingListWeb.Api.Models;

// Bu sınıf veritabanındaki ShoppingItems tablosuna karşılık gelir
public class ShoppingItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Unit { get; set; } = "adet";
    public bool IsPurchased { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
