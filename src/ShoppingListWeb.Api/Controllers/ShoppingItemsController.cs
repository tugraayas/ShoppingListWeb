using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingListWeb.Api.Data;
using ShoppingListWeb.Api.Models;
using ShoppingListWeb.Shared;

namespace ShoppingListWeb.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShoppingItemsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ShoppingItemsController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/shoppingitems — tüm ürünleri getir
    [HttpGet]
    public async Task<ActionResult<List<ShoppingItemDto>>> GetAll()
    {
        var items = await _db.ShoppingItems
            .OrderBy(i => i.AddedAt)
            .Select(i => ToDto(i))
            .ToListAsync();

        return Ok(items);
    }

    // POST api/shoppingitems — yeni ürün ekle
    [HttpPost]
    public async Task<ActionResult<ShoppingItemDto>> Create(CreateShoppingItemDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest("Ürün adı boş olamaz.");

        if (dto.Quantity <= 0)
            return BadRequest("Miktar 0'dan büyük olmalı.");

        var item = new ShoppingItem
        {
            Name      = dto.Name.Trim(),
            Quantity  = dto.Quantity,
            Unit      = string.IsNullOrWhiteSpace(dto.Unit) ? "adet" : dto.Unit.Trim(),
            AddedAt   = DateTime.UtcNow
        };

        _db.ShoppingItems.Add(item);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), ToDto(item));
    }

    // PATCH api/shoppingitems/{id}/toggle — alındı durumunu değiştir
    [HttpPatch("{id}/toggle")]
    public async Task<IActionResult> Toggle(int id)
    {
        var item = await _db.ShoppingItems.FindAsync(id);
        if (item is null) return NotFound();

        item.IsPurchased = !item.IsPurchased;
        await _db.SaveChangesAsync();

        return Ok(ToDto(item));
    }

    // DELETE api/shoppingitems/{id} — ürün sil
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.ShoppingItems.FindAsync(id);
        if (item is null) return NotFound();

        _db.ShoppingItems.Remove(item);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE api/shoppingitems/purchased — alınanları temizle
    [HttpDelete("purchased")]
    public async Task<IActionResult> ClearPurchased()
    {
        var purchased = await _db.ShoppingItems
            .Where(i => i.IsPurchased)
            .ToListAsync();

        _db.ShoppingItems.RemoveRange(purchased);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // Entity → DTO dönüşümü (veritabanı nesnesi → API yanıtı)
    private static ShoppingItemDto ToDto(ShoppingItem i) => new()
    {
        Id          = i.Id,
        Name        = i.Name,
        Quantity    = i.Quantity,
        Unit        = i.Unit,
        IsPurchased = i.IsPurchased,
        AddedAt     = i.AddedAt
    };
}
