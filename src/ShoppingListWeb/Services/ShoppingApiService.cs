using System.Net.Http.Json;
using ShoppingListWeb.Shared;

namespace ShoppingListWeb.Services;

// Eski ShoppingListService bellekte tutuyordu.
// Bu servis aynı işlemleri API üzerinden veritabanına yaptırır.
public class ShoppingApiService
{
    private readonly HttpClient _http;
    private const string Base = "api/shoppingitems";

    public ShoppingApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<ShoppingItemDto>> GetAllAsync()
    {
        var items = await _http.GetFromJsonAsync<List<ShoppingItemDto>>(Base);
        return items ?? new();
    }

    public async Task AddItemAsync(CreateShoppingItemDto dto)
    {
        await _http.PostAsJsonAsync(Base, dto);
    }

    public async Task ToggleAsync(int id)
    {
        await _http.PatchAsync($"{Base}/{id}/toggle", null);
    }

    public async Task DeleteAsync(int id)
    {
        await _http.DeleteAsync($"{Base}/{id}");
    }

    public async Task ClearPurchasedAsync()
    {
        await _http.DeleteAsync($"{Base}/purchased");
    }
}
