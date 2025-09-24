using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Data;

namespace UrlShortener.Api.Controllers;

[ApiController]
public class RedirectController : ControllerBase
{
    private readonly AppDbContext _context;
    public RedirectController(AppDbContext context) => _context = context;

    // npr. http://localhost:5057/l/abc123
    [HttpGet("/l/{slug}")]
    public async Task<IActionResult> Go(string slug)
    {
        var link = await _context.Links.FirstOrDefaultAsync(l => l.Slug == slug);
        if (link is null) return NotFound();

        return Redirect(link.TargetUrl); // 302 Found → Location: targetUrl
    }
}
