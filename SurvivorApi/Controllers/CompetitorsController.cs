using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurvivorApi.Data;
using SurvivorApi.Models;

namespace SurvivorApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompetitorsController : ControllerBase
{
    private readonly SurvivorDbContext _db;
    public CompetitorsController(SurvivorDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.Competitors.AsNoTracking().ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var comp = await _db.Competitors.Include(c => c.Category).FirstOrDefaultAsync(c => c.Id == id);
        return comp is null ? NotFound() : Ok(comp);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Competitor comp)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == comp.CategoryId))
            return BadRequest("Category not found.");

        _db.Competitors.Add(comp);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = comp.Id }, comp);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Competitor dto)
    {
        if (id != dto.Id) return BadRequest();
        _db.Entry(dto).State = EntityState.Modified;
        dto.ModifiedDate = DateTime.Now;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var comp = await _db.Competitors.FindAsync(id);
        if (comp is null) return NotFound();
        _db.Competitors.Remove(comp);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
