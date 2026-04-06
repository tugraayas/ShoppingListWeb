namespace ShoppingListWeb.Shared;

// Bu model hem API hem Blazor tarafında kullanılır
public class ShoppingItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Unit { get; set; } = "adet";
    public bool IsPurchased { get; set; }
    public DateTime AddedAt { get; set; }
}

// Yeni ürün eklerken kullanılır (Id ve AddedAt olmadan)
public class CreateShoppingItemDto
{
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public string Unit { get; set; } = "adet";
}
