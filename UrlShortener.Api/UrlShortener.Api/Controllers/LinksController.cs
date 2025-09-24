using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Data;
using UrlShortener.Api.Models;
using UrlShortener.Api.Dtos;
using UrlShortener.Api.Services;

namespace UrlShortener.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LinksController : ControllerBase
{
    private readonly AppDbContext _context;
    public LinksController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Link>>> GetAll()
        => await _context.Links.OrderByDescending(x => x.Id).ToListAsync();

    [HttpPost]
    public async Task<ActionResult<object>> Create(CreateLinkDto dto)
    {
        // 1) Validacija URL-a
        if (!Uri.TryCreate(dto.TargetUrl, UriKind.Absolute, out _))
            return BadRequest(new { message = "Invalid URL" });

        // 2) Odredi slug (custom ili random)
        var slug = string.IsNullOrWhiteSpace(dto.CustomSlug)
            ? await GenerateUniqueSlug()
            : dto.CustomSlug.Trim();

        // 3) Ako je custom, mora biti unikatan
        var exists = await _context.Links.AnyAsync(l => l.Slug == slug);
        if (exists) return Conflict(new { message = "Slug already exists" });

        // 4) Kreiraj entitet
        var link = new Link
        {
            Slug = slug,
            TargetUrl = dto.TargetUrl.Trim()
        };

        _context.Links.Add(link);
        await _context.SaveChangesAsync();

        // 5) Vrati rezultat
        return CreatedAtAction(nameof(GetAll), new { id = link.Id }, new
        {
            link.Id,
            link.Slug,
            link.TargetUrl,
            link.CreatedAt
        });
    }

    [HttpPut("{id}/slug")]
    public async Task<IActionResult> UpdateSlug(int id, [FromBody] UpdateSlugDto dto)
    {
        var link = await _context.Links.FindAsync(id);
        if (link == null)
            return NotFound();

        // ako je slug prazan ili whitespace
        if (string.IsNullOrWhiteSpace(dto.Slug))
            return BadRequest("Slug cannot be empty.");

        // provjeri da li već postoji slug
        bool slugExists = await _context.Links.AnyAsync(l => l.Slug == dto.Slug && l.Id != id);
        if (slugExists)
            return Conflict("Slug already in use.");

        link.Slug = dto.Slug;
        await _context.SaveChangesAsync();

        return Ok(link);
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var link = await _context.Links.FindAsync(id);
        if (link == null)
            return NotFound();

        _context.Links.Remove(link);
        await _context.SaveChangesAsync();

        return NoContent();
    }


    // Helper: pokuša par puta generisati unikatan slug
    private async Task<string> GenerateUniqueSlug()
    {
        for (int i = 0; i < 5; i++)
        {
            var s = SlugGenerator.RandomSlug(6);
            var exists = await _context.Links.AnyAsync(l => l.Slug == s);
            if (!exists) return s;
        }
        return SlugGenerator.RandomSlug(8); // fallback duži
    }
}
